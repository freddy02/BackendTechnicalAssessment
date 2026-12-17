using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using FluentValidation.TestHelper;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class ClientDtoValidatorTests
{
    private readonly ClientDtoValidator _validator = new(new IDocumentValidationStrategy[] { new NifValidationStrategy() });

    [Theory]
    [InlineData("nif", "11223344E")]
    [InlineData("NIF", "11223344e")]
    [InlineData("nie", "X1234567L")]
    [InlineData("cif", "B12345678")]
    [InlineData("passport", "1234")]
    public void Validate_WhenDocumentIsAcceptable_HasNoErrors(string docType, string docNum)
    {
        _validator.TestValidate(new ClientBuilder().WithDocType(docType).WithDocNum(docNum).BuildDto()).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("nif", "1122334E")]
    [InlineData("nif", "112233445E")]
    [InlineData("nif", "112233445")]
    [InlineData("nif", "E11223344")]
    [InlineData("nif", "11223344Ñ")]
    [InlineData("nif", "11223344E\n")]
    [InlineData("nif", " 11223344E")]
    [InlineData("nif", "١١٢٢٣٣٤٤E")]
    [InlineData("NIF", "X1234567L")]
    public void Validate_WhenNifFormatIsWrong_ReportsDocNum(string docType, string docNum)
    {
        _validator.TestValidate(new ClientBuilder().WithDocType(docType).WithDocNum(docNum).BuildDto())
            .ShouldHaveValidationErrorFor(x => x.DocNum)
            .WithErrorMessage("El NIF debe estar formado por 8 dígitos y 1 letra.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WhenDocNumIsMissing_ReportsOnlyThatItIsRequired(string? docNum)
    {
        var result = _validator.TestValidate(new ClientBuilder().WithDocNum(docNum).BuildDto());

        Assert.Equal("El número de documento es necesario.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Validate_WhenIdIsDefault_ReportsId()
    {
        _validator.TestValidate(new ClientBuilder().WithId(0).BuildDto())
            .ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("El Id del cliente es necesario.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_WhenEmailIsInvalid_ReportsEmail(string? email)
    {
        _validator.TestValidate(new ClientBuilder().WithEmail(email).BuildDto()).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WhenDocumentExceedsMaximumLengths_ReportsBothFields()
    {
        var result = _validator.TestValidate(
            new ClientBuilder().WithDocType(new string('x', 26)).WithDocNum(new string('1', 13)).BuildDto());

        result.ShouldHaveValidationErrorFor(x => x.DocType);
        result.ShouldHaveValidationErrorFor(x => x.DocNum);
    }

    [Fact]
    public void Validate_WhenAStrategyIsRegisteredForTheDocType_UsesItsVerdictAndMessage()
    {
        var passport = Substitute.For<IDocumentValidationStrategy>();
        passport.DocType.Returns("passport");
        passport.ErrorMessage.Returns("El pasaporte no es válido.");
        passport.IsValid("1234").Returns(false);
        var validator = new ClientDtoValidator(new[] { passport });

        validator.TestValidate(new ClientBuilder().WithDocType("PASSPORT").WithDocNum("1234").BuildDto())
            .ShouldHaveValidationErrorFor(x => x.DocNum)
            .WithErrorMessage("El pasaporte no es válido.");
    }

    [Fact]
    public void Validate_WhenNoStrategyIsRegistered_AcceptsAnyDocNum()
    {
        var validator = new ClientDtoValidator(Array.Empty<IDocumentValidationStrategy>());

        validator.TestValidate(new ClientBuilder().WithDocNum("not-a-nif").BuildDto())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Constructor_WhenTwoStrategiesShareADocType_Throws()
    {
        var strategies = new IDocumentValidationStrategy[] { new NifValidationStrategy(), new NifValidationStrategy() };

        Assert.Throws<ArgumentException>(() => new ClientDtoValidator(strategies));
    }
}
