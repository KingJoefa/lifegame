using System;
using System.Collections.Generic;

namespace LifeGame.Core
{
    /// <summary>
    /// The six life stats, clamped to 0-100. Applied and saved because the contract requires it;
    /// nothing in the slice shows or reads them.
    /// </summary>
    public sealed class Stats
    {
        public static readonly IReadOnlyList<string> Keys =
            new[] { "health", "money", "focus", "curiosity", "relationships", "reputation" };

        private readonly Dictionary<string, int> _values = new Dictionary<string, int>
        {
            { "health", 100 }, { "money", 0 }, { "focus", 50 },
            { "curiosity", 50 }, { "relationships", 50 }, { "reputation", 50 },
        };

        public Stats() { }

        internal Stats(IReadOnlyDictionary<string, int> values)
        {
            foreach (var key in Keys) _values[key] = values[key];
        }

        public int this[string key] => _values[key];

        public IReadOnlyDictionary<string, int> ToDictionary() => new Dictionary<string, int>(_values);

        internal void Apply(IReadOnlyDictionary<string, int> effects)
        {
            foreach (var e in effects) _values[e.Key] = Math.Max(0, Math.Min(100, _values[e.Key] + e.Value));
        }
    }
}
