using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LifeGame.Core
{
    internal static class StrictJson
    {
        /// <summary>Parses exactly one object. Dates stay strings; duplicate keys are errors.</summary>
        public static JObject ParseObject(string json)
        {
            using (var reader = new JsonTextReader(new StringReader(json ?? "")))
            {
                reader.DateParseHandling = DateParseHandling.None;
                reader.MaxDepth = 32;
                var obj = JObject.Load(reader, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
                });
                while (reader.Read())
                {
                    if (reader.TokenType != JsonToken.Comment)
                        throw new JsonReaderException("unexpected text after the JSON object");
                }
                return obj;
            }
        }
    }
}
