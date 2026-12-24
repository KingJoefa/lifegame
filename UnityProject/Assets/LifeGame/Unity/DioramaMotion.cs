using System.Collections.Generic;
using System.Linq;
using LifeGame.Core;
using UnityEngine;

namespace LifeGame.Unity
{
    /// <summary>
    /// Makes a diorama answer the player: part_ nodes move with a verb's progress, and the
    /// mem_ node of the current target brightens. Any node that is missing is skipped.
    /// </summary>
    public sealed class DioramaMotion
    {
        /// <summary>Change from the modelled pose, in Unity axes.</summary>
        private struct Pose
        {
            public Vector3 Move;
            public Vector3 Turn;
            public Vector3 Scale;

            public Pose(Vector3 move, Vector3 turn, Vector3 scale)
            {
                Move = move;
                Turn = turn;
                Scale = scale;
            }
        }

        private sealed class Motion
        {
            public string Memory;
            public Pose From, To;
            /// <summary>Height of a hop at the half-way point.</summary>
            public float Arc;
            /// <summary>Progress at which this part begins to move.</summary>
            public float StartsAt;
        }

        private static readonly Vector3 One = Vector3.one;
        private static readonly Pose Modelled = new Pose(Vector3.zero, Vector3.zero, One);

        // Numbers come from the geometry in art/blender/moments/*.py.
        private static readonly Dictionary<string, Motion> Motions = new Dictionary<string, Motion>
        {
            // Pulled up towards the pillow.
            { "part_blanket", new Motion { Memory = "home_bed", From = Modelled,
                To = new Pose(new Vector3(-0.45f, 0.18f, 0), Vector3.zero, One) } },
            // Modelled open at the right. Closed, its left edge moves 1.7 m and it stretches to keep the right edge still.
            { "part_curtain", new Motion { Memory = "home_window", To = Modelled,
                From = new Pose(new Vector3(-1.7f, 0, 0), Vector3.zero, new Vector3(3.43f, 1, 1)) } },
            // Modelled open. It starts ajar, because toys stick out of the box.
            { "part_toybox_lid", new Motion { Memory = "home_toybox", To = Modelled,
                From = new Pose(Vector3.zero, new Vector3(-45, 0, 0), One) } },
            // Nose to the left: rolls back towards the past and curves to its own left.
            { "part_bus", new Motion { Memory = "home_toybox", From = Modelled, StartsAt = 0.4f,
                To = new Pose(new Vector3(-1.1f, 0, -0.3f), new Vector3(0, -25, 0), One) } },
            // Picked up from the fourth place and put down away from it.
            { "part_fourth_plate", new Motion { Memory = "home_table", From = Modelled, Arc = 0.25f, StartsAt = 0.5f,
                To = new Pose(new Vector3(-0.22f, 0, 0), Vector3.zero, One) } },
            { "part_beans", new Motion { Memory = "home_garden", To = Modelled,
                From = new Pose(Vector3.zero, Vector3.zero, new Vector3(0.5f, 0.12f, 0.5f)) } },
            // Runs along the pickets by the distance the player draws it.
            { "part_stick", new Motion { Memory = "home_fence", From = Modelled,
                To = new Pose(new Vector3(2.5f, 0, 0), Vector3.zero, One) } },
        };

        private sealed class Part
        {
            public Motion Motion;
            public Transform Node;
            public Vector3 Position, Scale;
            public Quaternion Rotation;
        }

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private const float Highlight = 0.2f;

        private readonly List<Part> _parts = new List<Part>();
        private readonly Dictionary<string, Renderer[]> _memories = new Dictionary<string, Renderer[]>();
        private readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();
        private string _highlighted = "";

        public DioramaMotion(Transform diorama, IEnumerable<string> memoryIds)
        {
            foreach (var id in memoryIds)
            {
                var node = ArtSet.Find(diorama, "mem_" + id);
                if (node != null) _memories[id] = node.GetComponentsInChildren<Renderer>();
            }
            foreach (var pair in Motions)
            {
                var node = ArtSet.Find(diorama, pair.Key);
                if (node == null) continue;
                _parts.Add(new Part
                {
                    Motion = pair.Value,
                    Node = node,
                    Position = node.position,
                    Rotation = node.rotation,
                    Scale = node.localScale,
                });
            }
        }

        public bool Shows(string memoryId) => _memories.ContainsKey(memoryId);

        public void Draw(MomentPlay play)
        {
            foreach (var part in _parts)
            {
                var spot = play.Spots.FirstOrDefault(s => s.Id == part.Motion.Memory);
                if (spot != null) Apply(part, play.ShownProgress(spot));
            }
            SetHighlight(play.Target == null ? "" : play.Target.Id);
        }

        private static void Apply(Part part, float progress)
        {
            var m = part.Motion;
            var t = Mathf.InverseLerp(m.StartsAt, 1f, progress);
            var move = Vector3.Lerp(m.From.Move, m.To.Move, t) + Vector3.up * (m.Arc * Mathf.Sin(t * Mathf.PI));
            part.Node.position = part.Position + move;
            part.Node.rotation = Quaternion.Euler(Vector3.Lerp(m.From.Turn, m.To.Turn, t)) * part.Rotation;
            part.Node.localScale = Vector3.Scale(part.Scale, Vector3.Lerp(m.From.Scale, m.To.Scale, t));
        }

        private void SetHighlight(string id)
        {
            if (id == _highlighted) return;
            Tint(_highlighted, 0f);
            Tint(id, Highlight);
            _highlighted = id;
        }

        private void Tint(string id, float amount)
        {
            if (!_memories.TryGetValue(id, out var renderers)) return;
            foreach (var renderer in renderers)
            {
                var materials = renderer.sharedMaterials;
                for (var i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == null || !materials[i].HasProperty(BaseColor)) continue;
                    _block.Clear();
                    if (amount > 0f)
                        _block.SetColor(BaseColor, Color.Lerp(materials[i].GetColor(BaseColor), Color.white, amount));
                    renderer.SetPropertyBlock(_block, i); // an empty block removes the tint
                }
            }
        }
    }
}
