using System.Collections.Generic;
using System.Linq;
using LifeGame.Core;
using UnityEngine;

namespace LifeGame.Unity
{
    /// <summary>
    /// Draws one place: a moment, the packing room, the new room or the last shot.
    /// Reads game state every frame and never changes it.
    /// </summary>
    public sealed class SceneView
    {
        // Framing agreed with the art lane (art/blender/build.py).
        private const float CameraDistance = 17f, CameraHeight = 4.15f, CameraPitch = 8f, CameraFov = 16.5f;
        private const float ShelfTop = 0.9f, BoxWidth = 0.5f;
        // Ages 6, 10 and 17 from docs/ART_BIBLE.md. The head shrinks relative to the body as the child grows.
        private static readonly (float Height, float Head, float Root)[] Ages =
            { (1.1f, 1f, 0.89f), (1.35f, 0.92f, 1.12f), (1.7f, 0.76f, 1.49f) };

        private static readonly Color Floor = new Color(0.45f, 0.38f, 0.33f), Wall = new Color(0.62f, 0.56f, 0.5f);
        private static readonly Color Wood = new Color(0.5f, 0.36f, 0.24f), Pale = new Color(0.86f, 0.82f, 0.74f);
        private static readonly Color Sheet = new Color(0.6f, 0.6f, 0.62f), Coat = new Color(0.77f, 0.26f, 0.18f);
        private static readonly Color Found = new Color(0.45f, 0.6f, 0.5f), Active = new Color(1f, 0.85f, 0.35f);

        private readonly GameSession _session;
        private readonly GamePhase _phase;
        private readonly ArtSet _art;
        private readonly Greybox _grey;
        private readonly Camera _camera;
        private readonly SetLighting _lighting;
        private readonly Transform _root;
        private readonly float _length;
        private readonly Transform _player;
        private readonly Transform _box;
        private readonly Dictionary<string, Transform> _objects = new Dictionary<string, Transform>();
        /// <summary>The new room's own models: "kept_" ones show an unpacked object in use, "left_" ones its absence.</summary>
        private readonly Dictionary<string, GameObject> _keptModels = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, GameObject> _leftModels = new Dictionary<string, GameObject>();
        /// <summary>Where each object rests in this place: on the shelf, or at its station.</summary>
        private readonly Dictionary<string, Vector3> _rests = new Dictionary<string, Vector3>();
        private readonly Dictionary<string, GameObject> _patches = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Light> _lights = new Dictionary<string, Light>();
        private readonly Dictionary<string, Transform> _markers = new Dictionary<string, Transform>();
        private DioramaMotion _motion;
        private float _lastX;

        public SceneView(GameSession session, ArtSet art, Greybox grey, Camera camera, Light sun)
        {
            _session = session;
            _phase = session.Phase;
            _art = art;
            _grey = grey;
            _camera = camera;
            _root = new GameObject("Scene " + _phase).transform;

            var chapter = session.Chapter;
            var age = Ages.Length - 1;
            var set = chapter.Packing.Id;
            switch (_phase)
            {
                case GamePhase.Moment:
                    _length = session.Moment.LengthMetres;
                    age = Mathf.Min(chapter.Moments.IndexOf(session.Moment), age);
                    set = session.Moment.Id;
                    BuildMoment(session.Moment);
                    break;
                case GamePhase.NewRoom:
                    _length = chapter.Epilogue.LengthMetres;
                    set = chapter.Epilogue.Id;
                    BuildNewRoom(chapter);
                    break;
                default: // Packing, and the same room again behind the last shot and end card
                    _length = chapter.Packing.LengthMetres;
                    BuildHouse(chapter);
                    break;
            }

            _lighting = SetLighting.For(set);
            _lighting.Apply(sun);

            if (_phase == GamePhase.LastShot || _phase == GamePhase.EndCard) return; // the player has gone
            _player = BuildPlayer(age);
            if (_phase == GamePhase.Moment) return;
            _box = new GameObject("Box").transform;
            _box.SetParent(_root, false);
            if (AddProp("box_open", _box)) return;
            _grey.Box(_box, "base", 0, 0, 0, BoxWidth, 0.04f, 0.35f, Wood);
            _grey.Box(_box, "back", 0, 0, 0.17f, BoxWidth, 0.2f, 0.02f, Wood);
            for (var i = 0; i <= chapter.MaxKept; i++) // dividers make the number of spaces visible
                _grey.Box(_box, "divider", BoxWidth * ((float)i / chapter.MaxKept - 0.5f), 0, 0, 0.02f, 0.14f, 0.35f, Wood);
        }

        public void Destroy() => Object.Destroy(_root.gameObject);

        /// <param name="play">Null when nobody is walking.</param>
        public void Draw(ScenePlay play)
        {
            if (play != null) DrawPlayer(play.PlayerX);
            if (_phase == GamePhase.Moment)
            {
                _motion?.Draw((MomentPlay)play);
                DrawMarkers(play);
            }
            else DrawObjects(play);
            if (_phase == GamePhase.NewRoom) DrawTimeOfDay();
            DrawCamera(play);
        }

        // ---- Building

        private void BuildMoment(MomentContent moment)
        {
            var diorama = _art.PlaceDiorama(moment.Id, _root);
            if (diorama != null)
            {
                ArtSet.CheckAnchor(diorama, "anchor_player_start", moment.PlayerStartX);
                ArtSet.CheckAnchor(diorama, "anchor_exit", moment.ExitX);
                foreach (var m in moment.Memories) ArtSet.CheckAnchor(diorama, "anchor_" + m.Id, m.X);
                _motion = new DioramaMotion(diorama, moment.Memories.Select(m => m.Id));
            }
            else
            {
                BuildRoom();
                foreach (var m in moment.Memories)
                    _grey.Box(_root, m.Id, m.X, 0, 1f, 0.8f, 0.8f, 0.5f, ColorOf(m.Id));
                _grey.Box(_root, "exit", moment.ExitX + 0.3f, 0, 0.8f, 0.2f, 2f, 1f, Pale);
            }
            // Floor markers stand in for models that cannot react themselves.
            foreach (var m in moment.Memories.Where(m => _motion == null || !_motion.Shows(m.Id)))
                _markers[m.Id] = _grey.Box(_root, "marker", m.X, 0.02f, -0.4f, 0.3f, 0.04f, 0.12f, Sheet);
        }

        private void BuildHouse(ChapterContent chapter)
        {
            var diorama = _art.PlaceDiorama(chapter.Packing.Id, _root);
            if (diorama != null)
            {
                ArtSet.CheckAnchor(diorama, "anchor_player_start", chapter.Packing.PlayerStartX);
                ArtSet.CheckAnchor(diorama, "anchor_door", chapter.Packing.DoorX);
                foreach (var m in chapter.AllMemories) ArtSet.CheckAnchor(diorama, "anchor_pack_" + m.Id, m.PackX);
            }
            else
            {
                BuildRoom();
                var first = chapter.AllMemories.First().PackX;
                var last = chapter.AllMemories.Last().PackX;
                _grey.Box(_root, "shelf", (first + last) / 2, ShelfTop - 0.08f, 1f, last - first + 1f, 0.08f, 0.5f, Wood);
                _grey.Box(_root, "door", chapter.Packing.DoorX, 0, 1.4f, 0.9f, 2f, 0.1f, Pale);
            }
            foreach (var m in chapter.AllMemories)
            {
                // The model's anchor gives height and depth; X always comes from content.
                var rest = new Vector3(m.PackX, ShelfTop, 1f);
                var anchor = diorama == null ? null : ArtSet.Find(diorama, "anchor_pack_" + m.Id);
                if (anchor != null) rest = new Vector3(m.PackX, anchor.position.y, anchor.position.z);
                _rests[m.Id] = rest;

                if (_session.PlaceOf(m.Id) == Place.Unfound)
                {
                    var sheet = new GameObject("dust sheet").transform;
                    sheet.SetParent(_root, false);
                    sheet.localPosition = rest;
                    if (!AddProp("dust_sheet", sheet)) _grey.Box(sheet, "sheet", 0, 0, 0, 0.6f, 0.4f, 0.4f, Sheet);
                    continue;
                }
                _objects[m.Id] = BuildObject(m.Id);
                if (diorama == null) // the model already has pale places on its shelf
                    _patches[m.Id] = _grey.Box(_root, "patch", rest.x, rest.y, rest.z + 0.22f, 0.5f, 0.5f, 0.02f, Pale).gameObject;
                var light = new GameObject("light").AddComponent<Light>();
                light.transform.SetParent(_root, false);
                light.transform.localPosition = rest + new Vector3(0, 0.9f, -0.4f);
                light.type = LightType.Point;
                light.color = new Color(1f, 0.8f, 0.5f);
                light.range = 1.6f;
                light.intensity = 3f;
                _lights[m.Id] = light;
            }
        }

        private void BuildNewRoom(ChapterContent chapter)
        {
            var diorama = _art.PlaceDiorama(chapter.Epilogue.Id, _root);
            if (diorama != null)
            {
                ArtSet.CheckAnchor(diorama, "anchor_player_start", chapter.Epilogue.PlayerStartX);
                foreach (var s in chapter.Epilogue.Stations) ArtSet.CheckAnchor(diorama, "anchor_station_" + s.Id, s.X);
                foreach (var m in chapter.AllMemories)
                {
                    var kept = ArtSet.Find(diorama, "kept_" + m.Id);
                    var left = ArtSet.Find(diorama, "left_" + m.Id);
                    if (kept != null) _keptModels[m.Id] = kept.gameObject;
                    if (left != null) _leftModels[m.Id] = left.gameObject;
                }
            }
            else
            {
                BuildRoom();
                foreach (var s in chapter.Epilogue.Stations)
                    _grey.Box(_root, s.Id, s.X, 0, 1.1f, 2.2f, ShelfTop, 0.7f, Wood);
            }
            foreach (var id in _session.Packed)
            {
                _objects[id] = BuildObject(id);
                var station = chapter.Epilogue.Stations.First(s => s.MemoryIds.Contains(id));
                _rests[id] = new Vector3(station.X + (station.MemoryIds.IndexOf(id) - 1) * 0.7f, ShelfTop, 1f);
            }
        }

        private void BuildRoom()
        {
            _grey.Box(_root, "floor", _length / 2, -0.2f, 0.5f, _length + 1, 0.2f, 3f, Floor);
            _grey.Box(_root, "wall", _length / 2, 0, 1.6f, _length + 1, 3.2f, 0.1f, Wall);
        }

        private Transform BuildPlayer(int age)
        {
            var pivot = new GameObject("Player").transform;
            pivot.SetParent(_root, false);
            var (height, headScale, rootScale) = Ages[age];
            if (_art.Protagonist != null)
            {
                var model = Object.Instantiate(_art.Protagonist, pivot).transform;
                model.localPosition = Vector3.zero;
                var head = ArtSet.Find(model, "head");
                if (head != null) head.localScale *= headScale;
                pivot.localScale = Vector3.one * rootScale;
            }
            else
            {
                _grey.Box(pivot, "body", 0, 0, 0, 0.35f, height * 0.75f, 0.3f, Coat);
                _grey.Box(pivot, "head", 0.03f, height * 0.75f, 0, 0.3f, height * 0.25f, 0.3f, Pale);
            }
            return pivot;
        }

        /// <summary>One packable object with its origin at its base.</summary>
        private Transform BuildObject(string id)
        {
            var holder = new GameObject(id).transform;
            holder.SetParent(_root, false);
            if (!AddProp("prop_" + id, holder)) _grey.Box(holder, "object", 0, 0, 0, 0.4f, 0.35f, 0.3f, ColorOf(id));
            return holder;
        }

        /// <summary>Copies one named model out of the props file. False if there is none.</summary>
        private bool AddProp(string name, Transform parent)
        {
            var model = _art.Props == null ? null : ArtSet.Find(_art.Props.transform, name);
            if (model == null) return false;
            Object.Instantiate(model.gameObject, parent).transform.localPosition = Vector3.zero;
            return true;
        }

        private Color ColorOf(string id)
        {
            var ids = _session.Chapter.AllMemories.Select(m => m.Id).ToList();
            return Color.HSVToRGB(ids.IndexOf(id) / (float)ids.Count, 0.55f, 0.8f);
        }

        // ---- Drawing

        private void DrawPlayer(float x)
        {
            _player.localPosition = new Vector3(x, 0, 0);
            if (Mathf.Abs(x - _lastX) > 0.001f)
                _player.localRotation = Quaternion.Euler(0, x > _lastX ? 0 : 180, 0); // models face +X
            _lastX = x;
            if (_box != null) _box.localPosition = new Vector3(x, 0.75f, -0.4f);
        }

        private void DrawMarkers(ScenePlay play)
        {
            foreach (var spot in play.Spots)
            {
                if (!_markers.TryGetValue(spot.Id, out var marker)) continue;
                // The marker is the thing being drawn along, and widens with progress on any verb.
                marker.localPosition = new Vector3(spot.HandleX, marker.localPosition.y, marker.localPosition.z);
                marker.localScale = new Vector3(0.3f + spot.Verb.Progress * 0.9f, 0.04f, 0.12f);
                var color = spot == play.Target ? Active : _session.Found.Contains(spot.Id) ? Found : Sheet;
                _grey.Paint(marker.GetComponent<MeshRenderer>(), color);
            }
        }

        private void DrawObjects(ScenePlay play)
        {
            var chapter = _session.Chapter;
            foreach (var kept in _keptModels) kept.Value.SetActive(_session.PlaceOf(kept.Key) == Place.NewRoom);
            foreach (var left in _leftModels) left.Value.SetActive(!_session.Packed.Contains(left.Key));
            foreach (var pair in _objects)
            {
                var id = pair.Key;
                // Once the player has gone, whatever was carried is out of the house.
                var inHouse = !_session.Packed.Contains(id);
                if (_phase != GamePhase.NewRoom)
                {
                    if (_patches.TryGetValue(id, out var patch)) patch.SetActive(!inHouse);
                    _lights[id].enabled = inHouse;
                }

                if (inHouse)
                {
                    var lift = play?.Target != null && play.Target.Id == id ? 0.12f : 0f;
                    Put(pair.Value, _rests[id] + new Vector3(0, lift, 0), 1f);
                }
                else if (_session.PlaceOf(id) == Place.NewRoom && _phase == GamePhase.NewRoom)
                {
                    if (_keptModels.ContainsKey(id)) pair.Value.gameObject.SetActive(false);
                    else Put(pair.Value, _rests[id], 1f);
                }
                else if (_box != null)
                {
                    var slot = _session.Packed.ToList().IndexOf(id);
                    var width = BoxWidth / chapter.MaxKept;
                    var at = _box.localPosition + new Vector3(-BoxWidth / 2f + width * (slot + 0.5f), 0.05f, 0);
                    Put(pair.Value, at, 0.5f);
                }
                else
                {
                    pair.Value.gameObject.SetActive(false);
                }
            }

            // The empty box is set down at the window and stays there.
            if (_phase == GamePhase.NewRoom && _session.Packed.Count == 0 && _session.StationsDone.Contains("ledge"))
                _box.localPosition = new Vector3(chapter.Epilogue.Stations.First(s => s.Id == "ledge").X, 0, 0.4f);
        }

        private static void Put(Transform t, Vector3 position, float scale)
        {
            t.gameObject.SetActive(true);
            t.localPosition = position;
            t.localScale = Vector3.one * scale;
        }

        /// <summary>Evening, a later afternoon, then night.</summary>
        private void DrawTimeOfDay()
        {
            var tints = new[] { new Color(1f, 0.85f, 0.8f), new Color(1.3f, 1.2f, 1.05f), new Color(0.6f, 0.65f, 0.85f) };
            _lighting.ApplyAmbient(tints[Mathf.Min(_session.StationsDone.Count, tints.Length - 1)], Time.deltaTime);
        }

        private void DrawCamera(ScenePlay play)
        {
            var halfWidth = Mathf.Tan(CameraFov * 0.5f * Mathf.Deg2Rad) * CameraDistance * _camera.aspect;
            var x = _length / 2f;
            var back = 1f;
            if (play == null) back = Mathf.Max(1f, (_length + 0.5f) / (2f * halfWidth)); // the whole shelf at once
            else if (_length > 2f * halfWidth) x = Mathf.Clamp(play.PlayerX, halfWidth, _length - halfWidth);
            const float lookAt = 1.75f;
            _camera.fieldOfView = CameraFov;
            _camera.transform.position = new Vector3(x, lookAt + (CameraHeight - lookAt) * back, -CameraDistance * back);
            _camera.transform.rotation = Quaternion.Euler(CameraPitch, 0, 0);
        }
    }
}
