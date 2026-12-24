using System;
using System.Collections.Generic;
using LifeGame.Core;
using UnityEngine;

namespace LifeGame.Unity
{
    /// <summary>The only component in the scene. Everything else is made at runtime from content.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string FirstChapter = "home";
        private const string HoldTogglePref = "holdIsToggle";
        private const float LastShotSeconds = 8f;

        public ArtSet Art = new ArtSet();

        private GameSession _session;
        private GameInput _input;
        private GameUi _ui;
        private Greybox _grey;
        private Camera _camera;
        private Light _sun;
        private SceneView _view;
        private ScenePlay _play;
        private float _lastShotLeft;
        private bool _confirmingNewLife;

        private static bool HoldIsToggle
        {
            get => PlayerPrefs.GetInt(HoldTogglePref, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(HoldTogglePref, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private void Awake()
        {
#if !ENABLE_INPUT_SYSTEM
            Debug.LogError("[LifeGame] The Input System is off. Run LifeGame > Create Home Scene, then restart the editor.");
#endif
#if UNITY_EDITOR
            Art.FindInProject(); // new models show up without rebuilding the scene
#endif
            _grey = new Greybox(Art.Greybox);
            _camera = new GameObject("Camera", typeof(AudioListener)).AddComponent<Camera>();
            _camera.transform.SetParent(transform, false);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _sun = new GameObject("Sun").AddComponent<Light>();
            _sun.transform.SetParent(transform, false);
            _sun.type = LightType.Directional;
            _sun.shadows = LightShadows.Soft;

            _input = new GameInput();
            _ui = new GameUi(transform);
            _session = new GameSession(LoadChapters(), new SaveService(SaveStorage.ForThisPlatform()));
            EnterPhase();
        }

        private void OnDestroy() => _input?.Dispose();

        /// <summary>The first chapter, then each next one that has been written.</summary>
        private static List<ChapterContent> LoadChapters()
        {
            var chapters = new List<ChapterContent>();
            var id = FirstChapter;
            while (id != "" && !chapters.Exists(c => c.Id == id))
            {
                var file = Resources.Load<TextAsset>("Content/" + id);
                if (file == null)
                {
                    if (chapters.Count == 0) throw new InvalidOperationException("Resources/Content/" + id + ".json is missing");
                    break;
                }
                chapters.Add(ContentLoader.Load(file.text));
                id = chapters[chapters.Count - 1].NextChapterId;
            }
            return chapters;
        }

        private void Update()
        {
            _ui.Update();
            if (_play != null)
            {
                if (_input.BackPressed)
                {
                    Do(_session.ReturnToTitle);
                    return;
                }
                // A long frame, such as returning from another window, must not skip through a hold.
                _play.Tick(_input.Axis, _input.UsePressed, _input.UseHeld, Mathf.Min(Time.deltaTime, 0.1f));
                if (_play.Finished)
                {
                    EnterPhase();
                    return;
                }
                DrawHud();
            }
            else if (_session.Phase == GamePhase.LastShot)
            {
                _lastShotLeft -= Time.deltaTime;
                if (_lastShotLeft <= 0f) Do(_session.FinishLastShot);
            }
            _view?.Draw(_play);
        }

        private void DrawHud()
        {
            var title = _session.Phase == GamePhase.Moment ? _session.Moment.DisplayName
                : _session.Phase == GamePhase.Packing ? _session.Chapter.Choice.DisplayName
                : _session.Chapter.Epilogue.DisplayName;
            var instruction = (_play as PackingPlay)?.Instruction ?? "";
            _ui.DrawScene(title, _play, instruction, _input.UseName, _session.LastSaveSucceeded);
        }

        private void Do(Action change)
        {
            change();
            EnterPhase();
        }

        /// <summary>Rebuilds the screen for whatever phase the session is now in.</summary>
        private void EnterPhase()
        {
            _confirmingNewLife = false;
            _view?.Destroy();
            _view = null;
            _play = null;
            _ui.CloseMenu();
            _ui.HideScene();
            _camera.backgroundColor = new Color(0.12f, 0.13f, 0.2f);

            if (_session.Phase == GamePhase.Title)
            {
                OpenTitle();
                return;
            }

            switch (_session.Phase)
            {
                case GamePhase.Moment: _play = new MomentPlay(_session); break;
                case GamePhase.Packing: _play = new PackingPlay(_session); break;
                case GamePhase.NewRoom: _play = new NewRoomPlay(_session); break;
                case GamePhase.LastShot: _lastShotLeft = LastShotSeconds; break;
                case GamePhase.EndCard: OpenEndCard(); break;
            }
            if (_play != null) _play.HoldIsToggle = HoldIsToggle;
            _view = new SceneView(_session, Art, _grey, _camera, _sun);
            _view.Draw(_play);
        }

        private void OpenTitle(int focus = 0)
        {
            var lines = new List<string>();
            switch (_session.SaveStatus)
            {
                case SaveStatus.Corrupt: lines.Add("The saved life could not be read. A copy was kept."); break;
                case SaveStatus.Newer: lines.Add("The saved life is from a newer version. This one will not save."); break;
                case SaveStatus.Unavailable: lines.Add("Saving is not available right now."); break;
            }
            var buttons = new List<(string, Action)>();
            if (_session.CanContinue) buttons.Add(("Continue", () => { if (_session.Continue()) EnterPhase(); else OpenTitle(); }));
            buttons.Add((_confirmingNewLife ? "Press again to replace the life in progress" : "Begin", BeginPressed));
            buttons.Add((HoldIsToggle ? "Hold: press once to start and stop" : "Hold: keep the button down", () =>
            {
                HoldIsToggle = !HoldIsToggle;
                OpenTitle(buttons.Count - 1); // stay on the button just pressed
            }));
            _ui.OpenMenu("Life Journey", lines, buttons, focus);
        }

        private void BeginPressed()
        {
            if (!_session.CanContinue || _confirmingNewLife)
            {
                Do(_session.StartNewLife);
                return;
            }
            _confirmingNewLife = true;
            OpenTitle(1); // Continue is first, so this stays on Begin
        }

        private void OpenEndCard()
        {
            var buttons = new List<(string, Action)>();
            if (_session.NextChapter != null) buttons.Add(("Next chapter", () => Do(_session.StartNextChapter)));
            buttons.Add(("Pack again", () => Do(_session.PackAgain)));
            buttons.Add(("Start over", () => Do(_session.StartNewLife)));
            buttons.Add(("Title", () => Do(_session.ReturnToTitle)));
            _ui.OpenMenu(_session.Chapter.DisplayName + ", " + _session.Chapter.Ages, GameUi.EndCardLines(_session), buttons);
        }
    }
}
