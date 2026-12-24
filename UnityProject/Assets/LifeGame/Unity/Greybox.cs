using System.Collections.Generic;
using UnityEngine;

namespace LifeGame.Unity
{
    /// <summary>Coloured boxes, for anything that has no model yet.</summary>
    public sealed class Greybox
    {
        private readonly Material _base;
        private readonly Dictionary<Color, Material> _materials = new Dictionary<Color, Material>();

        public Greybox(Material baseMaterial) { _base = baseMaterial; }

        /// <summary>A box standing on y, centred on x and z.</summary>
        public Transform Box(Transform parent, string name, float x, float y, float z, float w, float h, float d, Color color)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            // Nothing uses physics. Naming these types also stops build stripping from removing them.
            Object.Destroy(box.GetComponent<BoxCollider>());
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = new Vector3(x, y + h / 2f, z);
            box.transform.localScale = new Vector3(w, h, d);
            Paint(box.GetComponent<MeshRenderer>(), color);
            return box.transform;
        }

        public void Paint(Renderer renderer, Color color)
        {
            if (!_materials.TryGetValue(color, out var material))
            {
                material = new Material(_base != null ? _base : renderer.sharedMaterial) { color = color };
                _materials[color] = material;
            }
            renderer.sharedMaterial = material;
        }
    }
}
