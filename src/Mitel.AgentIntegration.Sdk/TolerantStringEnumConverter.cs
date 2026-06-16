using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mitel.AgentIntegration.Sdk;

internal sealed class TolerantStringEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    private static readonly Dictionary<string, TEnum> Values = BuildValues();

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var number))
        {
            return Enum.IsDefined(typeof(TEnum), number)
                ? (TEnum)Enum.ToObject(typeof(TEnum), number)
                : default;
        }

        if (reader.TokenType != JsonTokenType.String)
        {
            return default;
        }

        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
        {
            return default;
        }

        return Values.TryGetValue(Normalize(value), out var parsed)
            ? parsed
            : default;
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static Dictionary<string, TEnum> BuildValues()
    {
        var values = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in Enum.GetNames<TEnum>())
        {
            values[Normalize(name)] = Enum.Parse<TEnum>(name);
        }

        return values;
    }

    private static string Normalize(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            if (char.IsLetterOrDigit(ch))
            {
                builder.Append(char.ToLowerInvariant(ch));
            }
        }

        return builder.ToString();
    }
}
