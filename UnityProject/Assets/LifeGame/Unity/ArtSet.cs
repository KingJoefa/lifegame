using System;
using System.Linq;
using LifeGame.Core;
using UnityEngine;

namespace LifeGame.Unity
{
    /// <summary>
    /// Models the game uses when they exist. Anything missing falls back to greybox.
    /// Filled by the editor, because these files are not in a Resources folder.
    /// </summary>
    [Serializable]
    public sealed class ArtSet
    {
        public const string Folder = "Assets/LifeGame/Art";

        public Material Greybox;
        public GameObject[] Dioramas = new GameObject[0];
        public GameObject Props;
        public GameObject Protagonist;

#if UNITY_EDITOR
        public void FindInProject()
        {
            Dioramas = Models("Dioramas");
            Props = Models("Props").FirstOrDefault();
            Protagonist = Models("Characters").FirstOrDefault(m => m.name == "protagonist");
        }

        /// <summary>Models and prefabs in one art folder. A prefab wins over a model of the same name.</summary>
        private static GameObject[] Models(string folder)
        {
            var path = Folder + "/" + folder;
            if (!UnityEditor.AssetDatabase.IsValidFolder(path)) return new GameObject[0];
            return UnityEditor.AssetDatabase.FindAssets("t:GameObject", new[] { path })
                .Select(UnityEditor.AssetDatabase.GUIDToAssetPath).Distinct()
                .OrderBy(p => p.EndsWith(".prefab") ? 0 : 1)
                .Select(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>)
                .Where(m => m != null).GroupBy(m => m.name).Select(g => g.First()).ToArray();
        }
#endif

        /// <summary>Places a diorama so that +X is the future, or returns null if there is no model.</summary>
        public Transform PlaceDiorama(string id, Transform parent)
        {
            var model = Dioramas.FirstOrDefault(d => d != null && d.name == id);
            if (model == null) return null;
            var root = UnityEngine.Object.Instantiate(model, parent).transform;
            root.localPosition = Vector3.zero;

            // A Blender export with default axes arrives turned half way round; the anchors reveal it.
            var start = Find(root, "anchor_player_start");
            var end = Find(root, "anchor_exit") ?? Find(root, "anchor_door");
            if (start != null && end != null && end.position.x < start.position.x)
                root.Rotate(0f, 180f, 0f, Space.World);

            // Lighting and framing belong to the game, not to the model file.
            foreach (var c in root.GetComponentsInChildren<Camera>()) c.enabled = false;
            foreach (var l in root.GetComponentsInChildren<Light>()) l.enabled = false;
            var sky = Find(root, "set_sky")?.GetComponent<Renderer>();
            if (sky != null) sky.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return root;
        }

        /// <summary>Content X is authoritative; a wrong anchor is an art bug and is reported, not followed.</summary>
        public static void CheckAnchor(Transform diorama, string anchor, float x)
        {
            var found = Find(diorama, anchor);
            if (found == null) Debug.LogError("[LifeGame] " + diorama.name + " has no " + anchor);
            else if (!ContentValidator.AnchorAgrees(x, found.position.x))
                Debug.LogError("[LifeGame] " + anchor + " is at " + found.position.x + " but content says " + x);
        }

        public static Transform Find(Transform root, string name) =>
            root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
    }
}
