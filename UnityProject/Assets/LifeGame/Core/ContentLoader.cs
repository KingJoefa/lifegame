using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LifeGame.Core
{
    public sealed class ContentException : Exception
    {
        public IReadOnlyList<string> Errors { get; }

        public ContentException(IReadOnlyList<string> errors)
            : base("Invalid chapter content:\n- " + string.Join("\n- ", errors))
        {
            Errors = errors;
        }
    }

    /// <summary>
    /// Reads chapter JSON by hand rather than by reflection, so managed code stripping in
    /// web builds cannot break it and every problem is reported with its path.
    /// </summary>
    public static class ContentLoader
    {
        /// <summary>Returns valid content or throws ContentException listing every problem.</summary>
        public static ChapterContent Load(string json)
        {
            var errors = new List<string>();
            var chapter = Parse(json, errors);
            if (chapter != null) errors.AddRange(ContentValidator.Validate(chapter));
            if (errors.Count > 0) throw new ContentException(errors);
            return chapter;
        }

        private static ChapterContent Parse(string json, List<string> errors)
        {
            JObject root;
            try
            {
                root = StrictJson.ParseObject(json);
            }
            catch (JsonException e)
            {
                errors.Add("not valid JSON: " + e.Message);
                return null;
            }

            var r = new Reader(root, "chapter", errors);
            var chapter = new ChapterContent
            {
                SchemaVersion = r.Int("schemaVersion"),
                Id = r.Text("id"),
                DisplayName = r.Text("displayName"),
                Ages = r.Text("ages"),
                Theme = r.Text("theme"),
                MaxKept = r.Int("maxKept"),
                NextChapterId = r.Text("nextChapterId"),
            };
            foreach (var m in r.Objects("moments")) chapter.Moments.Add(ParseMoment(m));

            var p = r.Object("packing");
            chapter.Packing = new PackingContent
            {
                Id = p.Text("id"),
                LengthMetres = p.Number("lengthMetres"),
                PlayerStartX = p.Number("playerStartX"),
                DoorX = p.Number("doorX"),
            };

            var e2 = r.Object("epilogue");
            chapter.Epilogue = new EpilogueContent
            {
                Id = e2.Text("id"),
                DisplayName = e2.Text("displayName"),
                LengthMetres = e2.Number("lengthMetres"),
                PlayerStartX = e2.Number("playerStartX"),
            };
            foreach (var s in e2.Objects("stations"))
            {
                chapter.Epilogue.Stations.Add(new StationContent
                {
                    Id = s.Text("id"),
                    X = s.Number("x"),
                    MemoryIds = s.Texts("memoryIds"),
                });
            }

            var c = r.Object("choice");
            chapter.Choice = new ChoiceContent
            {
                Id = c.Text("id"),
                DisplayName = c.Text("displayName"),
                Instruction = c.Text("instruction"),
            };
            return chapter;
        }

        private static MomentContent ParseMoment(Reader m)
        {
            var moment = new MomentContent
            {
                Id = m.Text("id"),
                DisplayName = m.Text("displayName"),
                Function = m.Text("function"),
                LengthMetres = m.Number("lengthMetres"),
                PlayerStartX = m.Number("playerStartX"),
                ExitX = m.Number("exitX"),
            };
            foreach (var x in m.Objects("memories"))
            {
                moment.Memories.Add(new MemoryContent
                {
                    Id = x.Text("id"),
                    Verb = x.Text("verb"),
                    DrawMetres = x.OptionalNumber("drawMetres"),
                    PackX = x.Number("packX"),
                    Label = x.Text("label"),
                    Kind = x.Text("kind"),
                    X = x.Number("x"),
                    Radius = x.Number("radius"),
                    Text = x.Text("text"),
                    KeptEcho = x.Text("keptEcho"),
                    ReleasedEcho = x.Text("releasedEcho"),
                    Effects = x.IntMap("effects"),
                });
            }
            return moment;
        }

        private sealed class Reader
        {
            private readonly JObject _obj;
            private readonly string _path;
            private readonly List<string> _errors;

            public Reader(JObject obj, string path, List<string> errors)
            {
                _obj = obj;
                _path = path;
                _errors = errors;
            }

            public string Text(string key) => ToText(_obj[key], key);

            public int Int(string key) => ToInt(_obj[key], key);

            public float Number(string key)
            {
                var t = _obj[key];
                if (t != null && (t.Type == JTokenType.Integer || t.Type == JTokenType.Float))
                {
                    var value = Convert.ToDouble(((JValue)t).Value, CultureInfo.InvariantCulture);
                    if (Math.Abs(value) <= 100000) return (float)value; // also rejects NaN and infinity
                }
                return Fail(key, "a finite number", 0f);
            }

            public float? OptionalNumber(string key) => _obj.ContainsKey(key) ? Number(key) : (float?)null;

            public Dictionary<string, int> IntMap(string key)
            {
                var map = new Dictionary<string, int>();
                if (!(_obj[key] is JObject o)) return Fail(key, "an object", map);
                foreach (var p in o.Properties()) map[p.Name] = ToInt(p.Value, key + "." + p.Name);
                return map;
            }

            public Reader Object(string key)
            {
                if (_obj[key] is JObject o) return new Reader(o, _path + "." + key, _errors);
                // An empty stand-in lets parsing go on, so one missing section still lists all its fields.
                return new Reader(Fail(key, "an object", new JObject()), _path + "." + key, _errors);
            }

            public List<string> Texts(string key)
            {
                var list = new List<string>();
                if (!(_obj[key] is JArray array)) return Fail(key, "an array", list);
                for (var i = 0; i < array.Count; i++) list.Add(ToText(array[i], key + "[" + i + "]"));
                return list;
            }

            public List<Reader> Objects(string key)
            {
                var list = new List<Reader>();
                if (!(_obj[key] is JArray array)) return Fail(key, "an array", list);
                for (var i = 0; i < array.Count; i++)
                {
                    var item = key + "[" + i + "]";
                    if (array[i] is JObject o) list.Add(new Reader(o, _path + "." + item, _errors));
                    else Fail<object>(item, "an object", null);
                }
                return list;
            }

            private string ToText(JToken t, string key) =>
                t != null && t.Type == JTokenType.String ? (string)t : Fail(key, "a string", "");

            private int ToInt(JToken t, string key)
            {
                if (t != null && t.Type == JTokenType.Integer && ((JValue)t).Value is long v
                    && v >= int.MinValue && v <= int.MaxValue) return (int)v;
                return Fail(key, "a whole number", 0);
            }

            private T Fail<T>(string key, string expected, T fallback)
            {
                _errors.Add(_path + "." + key + " must be " + expected);
                return fallback;
            }
        }
    }
}
