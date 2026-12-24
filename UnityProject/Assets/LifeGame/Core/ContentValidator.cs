using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LifeGame.Core
{
    /// <summary>Enforces docs/contracts/CONTENT.md. Returns every problem, not just the first.</summary>
    public static class ContentValidator
    {
        public const int SchemaVersion = 1;
        public const int MaxEffect = 20;
        public const float AnchorTolerance = 0.05f;
        public const float FirstPackX = 2.5f;
        public const float PackSpacing = 1.3f;

        private static readonly string[] Functions = { "setup", "rupture", "resolution" };
        private static readonly Regex SnakeCase = new Regex("^[a-z][a-z0-9]*(_[a-z0-9]+)*\\z");

        /// <summary>Content rule 5. The epsilon absorbs float noise at exactly 0.05 m.</summary>
        public static bool AnchorAgrees(float contentX, float anchorX) =>
            Math.Abs(contentX - anchorX) <= AnchorTolerance + 0.0001f;

        public static List<string> Validate(ChapterContent c)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();

            if (c.SchemaVersion != SchemaVersion)
                errors.Add("schemaVersion " + c.SchemaVersion + " is not supported, expected " + SchemaVersion);

            CheckId(c.Id, "chapter", ids, errors);
            CheckText(c.DisplayName, "chapter.displayName", errors);
            CheckText(c.Ages, "chapter.ages", errors);
            CheckText(c.Theme, "chapter.theme", errors);
            if (c.MaxKept < 1) errors.Add("maxKept must be at least 1");
            if (c.NextChapterId != "")
            {
                if (!SnakeCase.IsMatch(c.NextChapterId)) errors.Add("nextChapterId must be empty or snake_case");
                if (c.NextChapterId == c.Id) errors.Add("nextChapterId must not be the chapter itself");
            }

            if (c.Moments.Count == 0) errors.Add("chapter has no moments");
            foreach (var m in c.Moments) CheckMoment(m, ids, errors);
            CheckPacking(c, ids, errors);
            CheckEpilogue(c, ids, errors);

            // The packing room is where the choice happens, so the two share one ID.
            if (c.Choice.Id != c.Packing.Id) errors.Add("choice.id must equal packing.id");
            CheckText(c.Choice.DisplayName, "choice.displayName", errors);
            CheckText(c.Choice.Instruction, "choice.instruction", errors);
            return errors;
        }

        /// <summary>IDs are unique across all chapters, because saves refer to them.</summary>
        public static List<string> ValidateAll(IEnumerable<ChapterContent> chapters)
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            foreach (var c in chapters)
            {
                errors.AddRange(Validate(c));
                var own = new[] { c.Id, c.Packing.Id, c.Epilogue.Id }
                    .Concat(c.Moments.Select(m => m.Id))
                    .Concat(c.AllMemories.Select(m => m.Id))
                    .Concat(c.Epilogue.Stations.Select(s => s.Id))
                    .Distinct();
                foreach (var id in own)
                    if (!ids.Add(id)) errors.Add("id '" + id + "' is used by more than one chapter");
            }
            return errors;
        }

        private static void CheckMoment(MomentContent m, HashSet<string> ids, List<string> errors)
        {
            CheckId(m.Id, "moment", ids, errors);
            CheckText(m.DisplayName, m.Id + ".displayName", errors);
            if (!Functions.Contains(m.Function))
                errors.Add(m.Id + ".function '" + m.Function + "' must be one of " + string.Join(", ", Functions));
            if (!(m.PlayerStartX >= 0 && m.PlayerStartX < m.ExitX && m.ExitX <= m.LengthMetres))
                errors.Add(m.Id + " needs 0 <= playerStartX < exitX <= lengthMetres");
            if (m.Memories.Count == 0) errors.Add(m.Id + " has no memories");

            foreach (var x in m.Memories)
            {
                CheckId(x.Id, "memory", ids, errors);
                CheckText(x.Label, x.Id + ".label", errors);
                CheckText(x.Text, x.Id + ".text", errors);
                CheckText(x.KeptEcho, x.Id + ".keptEcho", errors);
                CheckText(x.ReleasedEcho, x.Id + ".releasedEcho", errors);
                if (!Verbs.IsKnown(x.Verb)) errors.Add(x.Id + ".verb '" + x.Verb + "' is not known");
                else if (Verbs.KindOf(x.Verb) != x.Kind)
                    errors.Add(x.Id + ".kind must be '" + Verbs.KindOf(x.Verb) + "' for verb '" + x.Verb + "'");
                if (x.Verb == "draw" && !(x.DrawMetres > 0)) errors.Add(x.Id + ".drawMetres must be positive for a draw");
                if (x.Verb != "draw" && x.DrawMetres != null) errors.Add(x.Id + ".drawMetres is only for a draw");
                if (x.Radius <= 0) errors.Add(x.Id + ".radius must be positive");
                if (x.X < 0 || x.X >= m.ExitX) errors.Add(x.Id + ".x must be reachable, between 0 and exitX");
                if (m.Memories.Any(o => o != x && o.X == x.X)) errors.Add(x.Id + ".x is shared with another memory");
                foreach (var e in x.Effects)
                {
                    if (!Stats.Keys.Contains(e.Key)) errors.Add(x.Id + ".effects has unknown stat '" + e.Key + "'");
                    if (e.Value < -MaxEffect || e.Value > MaxEffect)
                        errors.Add(x.Id + ".effects." + e.Key + " must be between -20 and 20");
                }
            }
        }

        private static void CheckPacking(ChapterContent c, HashSet<string> ids, List<string> errors)
        {
            var p = c.Packing;
            CheckId(p.Id, "packing", ids, errors);
            if (!(p.PlayerStartX >= 0 && p.PlayerStartX < p.DoorX && p.DoorX <= p.LengthMetres))
                errors.Add("packing needs 0 <= playerStartX < doorX <= lengthMetres");
            var n = 0;
            foreach (var m in c.AllMemories)
            {
                var expected = FirstPackX + PackSpacing * n++;
                if (Math.Abs(m.PackX - expected) > 0.001f)
                    errors.Add(m.Id + ".packX must be " + expected.ToString("0.0#",
                        System.Globalization.CultureInfo.InvariantCulture));
                if (m.PackX >= p.DoorX) errors.Add(m.Id + ".packX must be before the door");
            }
        }

        private static void CheckEpilogue(ChapterContent c, HashSet<string> ids, List<string> errors)
        {
            var e = c.Epilogue;
            CheckId(e.Id, "epilogue", ids, errors);
            CheckText(e.DisplayName, "epilogue.displayName", errors);
            if (!(e.PlayerStartX >= 0 && e.PlayerStartX < e.LengthMetres))
                errors.Add("epilogue needs 0 <= playerStartX < lengthMetres");
            if (e.Stations.Count == 0) errors.Add("epilogue has no stations");
            foreach (var s in e.Stations)
            {
                CheckId(s.Id, "station", ids, errors);
                if (s.X < 0 || s.X > e.LengthMetres) errors.Add(s.Id + ".x must be inside the room");
                if (e.Stations.Any(o => o != s && o.X == s.X)) errors.Add(s.Id + ".x is shared with another station");
            }
            var placed = e.Stations.SelectMany(s => s.MemoryIds).ToList();
            foreach (var id in placed.Distinct().Where(id => c.FindMemory(id) == null))
                errors.Add("station lists unknown memory '" + id + "'");
            foreach (var m in c.AllMemories)
                if (placed.Count(id => id == m.Id) != 1) errors.Add(m.Id + " must appear in exactly one station");
        }

        private static void CheckId(string id, string what, HashSet<string> ids, List<string> errors)
        {
            if (!SnakeCase.IsMatch(id)) errors.Add(what + " id '" + id + "' must be snake_case");
            else if (!ids.Add(id)) errors.Add("id '" + id + "' is used more than once");
        }

        private static void CheckText(string text, string where, List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(text)) errors.Add(where + " must not be empty");
        }
    }
}
