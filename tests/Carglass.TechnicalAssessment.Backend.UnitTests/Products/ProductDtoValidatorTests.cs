using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using FluentValidation.TestHelper;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Products;

public class ProductDtoValidatorTests
{
    private readonly ProductDtoValidator _validator = new();

    [Fact]
    public void Validate_WhenIdAndNameArePresent_HasNoErrors()
    {
        _validator.TestValidate(new ProductBuilder().WithId(1).WithProductName("Luna").BuildDto()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenIdIsDefault_ReportsId()
    {
        _validator.TestValidate(new ProductBuilder().WithId(0).BuildDto()).ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WhenNameIsMissing_ReportsProductName(string? name)
    {
        _validator.TestValidate(new ProductBuilder().WithProductName(name).BuildDto())
            .ShouldHaveValidationErrorFor(x => x.ProductName);
    }
}
