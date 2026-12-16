using System.Text.Json;
using Carglass.TechnicalAssessment.Backend.Api.Serialization;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Serialization;

public class DateTimeJsonConverterTests
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new DateTimeJsonConverter() } };

    [Theory]
    [InlineData("\"2019-01-09 14:26:17\"")]
    [InlineData("\"2019-01-09T14:26:17\"")]
    public void Read_AcceptsReadmeFormatAndIso8601(string json)
    {
        Assert.Equal(new DateTime(2019, 1, 9, 14, 26, 17), JsonSerializer.Deserialize<DateTime>(json, Options));
    }

    [Theory]
    [InlineData("\"09/01/2019\"")]
    [InlineData("\"\"")]
    [InlineData("null")]
    [InlineData("20190109")]
    public void Read_WhenValueIsNotADate_ThrowsJsonException(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DateTime>(json, Options));
    }

    [Fact]
    public void Write_UsesReadmeFormat()
    {
        Assert.Equal("\"2019-01-09 14:26:17\"", JsonSerializer.Serialize(new DateTime(2019, 1, 9, 14, 26, 17), Options));
    }
}
