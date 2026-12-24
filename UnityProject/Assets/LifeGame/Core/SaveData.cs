using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LifeGame.Core
{
    /// <summary>Everything on disk. Progress is stored by ID, never by index, so content can be reordered.</summary>
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        private const int MaxCharacters = 4 * 1024 * 1024;

        public GamePhase Phase;
        public string ChapterId = "";
        /// <summary>Empty unless Phase is Moment.</summary>
        public string MomentId = "";
        public IReadOnlyDictionary<string, int> Stats = new Dictionary<string, int>();
        /// <summary>Found in this life, all chapters, in the order found.</summary>
        public IReadOnlyList<string> Found = new List<string>();
        /// <summary>In the box, current chapter.</summary>
        public IReadOnlyList<string> Packed = new List<string>();
        public IReadOnlyDictionary<string, string> LastPutBack = new Dictionary<string, string>();
        /// <summary>Taken out of the box in the new room.</summary>
        public IReadOnlyList<string> Unpacked = new List<string>();
        public IReadOnlyList<string> StationsDone = new List<string>();
        public IReadOnlyList<FinishedRun> Runs = new List<FinishedRun>();

        public string ToJson()
        {
            var stats = new JObject();
            foreach (var s in Stats) stats[s.Key] = s.Value;
            return new JObject
            {
                ["version"] = CurrentVersion,
                ["phase"] = Phase.ToString(),
                ["chapterId"] = ChapterId,
                ["momentId"] = MomentId,
                ["stats"] = stats,
                ["found"] = new JArray(Found),
                ["packed"] = new JArray(Packed),
                ["lastPutBack"] = FromMap(LastPutBack),
                ["unpacked"] = new JArray(Unpacked),
                ["stationsDone"] = new JArray(StationsDone),
                ["runs"] = new JArray(Runs.Select(r => new JObject
                {
                    ["chapterId"] = r.ChapterId,
                    ["found"] = new JArray(r.Found),
                    ["packed"] = new JArray(r.Packed),
                    ["lastPutBack"] = FromMap(r.LastPutBack),
                })),
            }.ToString(Formatting.Indented);
        }

        /// <summary>Reads any text without throwing. Data is null unless the status is Ready.</summary>
        public static SaveStatus TryParse(string json, out SaveData data)
        {
            data = null;
            if (json == null || json.Length > MaxCharacters) return SaveStatus.Corrupt;
            try
            {
                var o = StrictJson.ParseObject(json);
                // Checked first and alone: a newer format may have changed every other field.
                var version = Require(o["version"], JTokenType.Integer).Value<long>();
                if (version > CurrentVersion) return SaveStatus.Newer;
                if (version < 1) return SaveStatus.Corrupt;

                var phaseName = Text(o["phase"]);
                if (!Enum.TryParse(phaseName, out GamePhase phase) || phase.ToString() != phaseName
                    || phase == GamePhase.Title) return SaveStatus.Corrupt;

                var stats = new Dictionary<string, int>();
                foreach (var key in Core.Stats.Keys)
                {
                    var value = Require(o["stats"]?[key], JTokenType.Integer).Value<long>();
                    if (value < 0 || value > 100) return SaveStatus.Corrupt;
                    stats[key] = (int)value;
                }

                data = new SaveData
                {
                    Phase = phase,
                    ChapterId = Text(o["chapterId"]),
                    MomentId = Text(o["momentId"]),
                    Stats = stats,
                    Found = Texts(o["found"]),
                    Packed = Texts(o["packed"]),
                    LastPutBack = ToMap(o["lastPutBack"]),
                    Unpacked = Texts(o["unpacked"]),
                    StationsDone = Texts(o["stationsDone"]),
                    Runs = Require(o["runs"], JTokenType.Array).Select(r => new FinishedRun(
                        Text(r["chapterId"]), Texts(r["found"]), Texts(r["packed"]), ToMap(r["lastPutBack"]))).ToList(),
                };
                return SaveStatus.Ready;
            }
            catch (Exception)
            {
                // Any malformed shape is the same outcome for the player: this file cannot be read.
                data = null;
                return SaveStatus.Corrupt;
            }
        }

        private static JObject FromMap(IReadOnlyDictionary<string, string> map)
        {
            var o = new JObject();
            foreach (var p in map) o[p.Key] = p.Value;
            return o;
        }

        private static Dictionary<string, string> ToMap(JToken token) =>
            ((JObject)Require(token, JTokenType.Object)).Properties().ToDictionary(p => p.Name, p => Text(p.Value));

        private static JToken Require(JToken token, JTokenType type)
        {
            if (token == null || token.Type != type) throw new FormatException("expected " + type);
            return token;
        }

        private static string Text(JToken token) => (string)Require(token, JTokenType.String);

        private static List<string> Texts(JToken token)
        {
            var list = Require(token, JTokenType.Array).Select(Text).ToList();
            if (list.Distinct().Count() != list.Count) throw new FormatException("duplicate id");
            return list;
        }
    }
}
