using Carglass.TechnicalAssessment.Backend.Dtos;
using FluentValidation.TestHelper;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Products;

public class ProductDtoValidatorTests
{
    private readonly ProductDtoValidator _validator = new();

    [Fact]
    public void Validate_WhenIdAndNameArePresent_HasNoErrors()
    {
        _validator.TestValidate(new ProductDto { Id = 1, ProductName = "Luna" }).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WhenIdIsDefault_ReportsId()
    {
        _validator.TestValidate(new ProductDto { ProductName = "Luna" }).ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WhenNameIsMissing_ReportsProductName(string? name)
    {
        _validator.TestValidate(new ProductDto { Id = 1, ProductName = name })
            .ShouldHaveValidationErrorFor(x => x.ProductName);
    }
}
