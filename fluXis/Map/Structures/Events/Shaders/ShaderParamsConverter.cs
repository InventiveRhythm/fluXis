using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace fluXis.Map.Structures.Events.Shaders;

/// <summary>
/// Legacy:
/// Before it only supported up to 3 predefined strength values
/// {
///     "Strength1": 1.2,
///     "Strength2": 0.1,
///     "Strength3": 4.5,
///     "Strength..." : 0.5 // >3 Supported by this converter now.
/// }
///
/// Current:
/// [1.2, 0.1, 4.5, 0.5, ...]
/// </summary>
public class ShaderParamsConverter : JsonConverter<List<float>>
{
    public override bool CanWrite => false;

    public override void WriteJson(JsonWriter writer, List<float> value, JsonSerializer serializer)
        => throw new InvalidOperationException();

    public override List<float> ReadJson(
        JsonReader reader,
        Type objectType,
        List<float> existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        var token = JToken.Load(reader);
        const string str = "strength";

        switch (token.Type)
        {
            case JTokenType.Array:
                return token.ToObject<List<float>>(serializer);

            case JTokenType.Object:
            {
                var strengths = new SortedDictionary<int, float>();

                foreach (var prop in ((JObject)token).Properties())
                {
                    if (!prop.Name.StartsWith(str, StringComparison.InvariantCultureIgnoreCase))
                        continue;

                    string suffix = prop.Name[str.Length..];
                    int idx = suffix.Length == 0 ? 1 : int.TryParse(suffix, out int i) ? i : -1;

                    if (idx < 0)
                        continue;

                    strengths[idx - 1] = prop.Value.ToObject<float>(serializer);
                }

                return [.. strengths.Values];
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(token.Type), "Shader Params Token wasn't a list nor a generic object");
        }
    }
}
