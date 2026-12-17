using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class NifValidationStrategyTests
{
    private readonly NifValidationStrategy _strategy = new();

    [Fact]
    public void DocType_IsNif()
    {
        Assert.Equal("nif", _strategy.DocType);
    }

    [Theory]
    [InlineData("11223344E")]
    [InlineData("11223344e")]
    public void IsValid_WhenDocNumHasEightDigitsAndALetter_ReturnsTrue(string docNum)
    {
        Assert.True(_strategy.IsValid(docNum));
    }

    [Theory]
    [InlineData("1122334E")]
    [InlineData("112233445E")]
    [InlineData("E11223344")]
    [InlineData("11223344E\n")]
    [InlineData("١١٢٢٣٣٤٤E")]
    public void IsValid_WhenDocNumHasAnotherShape_ReturnsFalse(string docNum)
    {
        Assert.False(_strategy.IsValid(docNum));
    }
}
