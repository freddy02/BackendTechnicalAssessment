using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Carglass.TechnicalAssessment.Backend.Api.Serialization;

public class DateTimeJsonConverter : JsonConverter<DateTime>
{
    public const string Format = "yyyy-MM-dd HH:mm:ss";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException();
        }

        if (DateTime.TryParseExact(reader.GetString(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            || reader.TryGetDateTime(out value))
        {
            return value;
        }

        throw new JsonException($"Expected a date formatted as '{Format}' or ISO 8601.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
