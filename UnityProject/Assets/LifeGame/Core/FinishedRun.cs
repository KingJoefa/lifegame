using System.Collections.Generic;
using System.Linq;

namespace LifeGame.Core
{
    /// <summary>What one finished run found, carried and left. Never changes once made.</summary>
    public sealed class FinishedRun
    {
        public string ChapterId { get; }
        public IReadOnlyList<string> Found { get; }
        public IReadOnlyList<string> Packed { get; }
        /// <summary>Moment ID to the last memory put back from it.</summary>
        public IReadOnlyDictionary<string, string> LastPutBack { get; }

        public IEnumerable<string> LeftBehind => Found.Where(id => !Packed.Contains(id));

        public FinishedRun(string chapterId, IEnumerable<string> found, IEnumerable<string> packed,
            IReadOnlyDictionary<string, string> lastPutBack)
        {
            ChapterId = chapterId;
            Found = found.ToList().AsReadOnly();
            Packed = packed.ToList().AsReadOnly();
            LastPutBack = lastPutBack.ToDictionary(p => p.Key, p => p.Value);
        }
    }
}
