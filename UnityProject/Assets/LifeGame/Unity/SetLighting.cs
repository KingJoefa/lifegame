using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LifeGame.Unity
{
    /// <summary>One sun and a gradient ambient per set, copied from SUN and WORLD in art/blender/moments/*.py.</summary>
    public sealed class SetLighting
    {
        /// <summary>Unity light intensity per unit of Blender sun energy. A first guess; tune on a real screen.</summary>
        private const float SunScale = 0.25f;

        private readonly Vector3 _sunDirection;
        private readonly Color _sunColor;
        private readonly float _sunIntensity;
        private readonly Color _world;

        /// <param name="sun">Blender direction the light travels.</param>
        /// <param name="sunColor">Blender colour, which is linear.</param>
        private SetLighting(Vector3 sun, Color sunColor, float energy, Color32 world, float strength)
        {
            _sunDirection = new Vector3(sun.x, sun.z, sun.y); // Blender (x, y, z) is Unity (x, z, y)
            _sunColor = sunColor.gamma;
            _sunIntensity = energy * SunScale;
            _world = (Color)world * (strength * 1.6f);
        }

        private static readonly Dictionary<string, SetLighting> Sets = new Dictionary<string, SetLighting>
        {
            { "morning_light", new SetLighting(new Vector3(-.42f, -1f, -.80f), new Color(1f, .80f, .56f), 7.5f,
                new Color32(0xFF, 0xDD, 0xB8, 255), .60f) },
            { "kitchen_warmth", new SetLighting(new Vector3(-.55f, -1f, -.85f), new Color(1f, .76f, .46f), 6.5f,
                new Color32(0xFF, 0xD9, 0xA0, 255), .55f) },
            { "backyard_discovery", new SetLighting(new Vector3(.75f, .62f, -.66f), new Color(1f, .80f, .55f), 4.6f,
                new Color32(0xDD, 0xE3, 0xF0, 255), .50f) },
            { "letting_go", new SetLighting(new Vector3(-.62f, -1f, -.95f), new Color(1f, .92f, .78f), 5.5f,
                new Color32(0xF1, 0xEC, 0xE4, 255), .55f) },
            { "new_room", new SetLighting(new Vector3(.30f, -1f, -.72f), new Color(1f, .66f, .32f), 5.0f,
                new Color32(0xA9, 0xBC, 0xE0, 255), .42f) },
        };

        /// <summary>Sets without an entry use the packing room's neutral daylight.</summary>
        public static SetLighting For(string setId) =>
            Sets.TryGetValue(setId, out var set) ? set : Sets["letting_go"];

        public void Apply(Light sun)
        {
            sun.transform.rotation = Quaternion.LookRotation(_sunDirection);
            sun.color = _sunColor;
            sun.intensity = _sunIntensity;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            ApplyAmbient(Color.white, 1f);
        }

        /// <summary>Moves the ambient light towards the set's own colours times a tint.</summary>
        public void ApplyAmbient(Color tint, float amount)
        {
            var sky = _world * tint;
            RenderSettings.ambientSkyColor = Color.Lerp(RenderSettings.ambientSkyColor, sky, amount);
            RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientEquatorColor, sky * 0.8f, amount);
            RenderSettings.ambientGroundColor = Color.Lerp(RenderSettings.ambientGroundColor,
                sky * new Color(0.5f, 0.42f, 0.36f), amount);
        }
    }
}
