using Carglass.TechnicalAssessment.Backend.Dtos;
using FluentValidation.TestHelper;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

public class ClientDtoValidatorTests
{
    private readonly ClientDtoValidator _validator = new();

    [Theory]
    [InlineData("nif", "11223344E")]
    [InlineData("NIF", "11223344e")]
    [InlineData("nie", "X1234567L")]
    [InlineData("cif", "B12345678")]
    [InlineData("passport", "1234")]
    public void Validate_WhenDocumentIsAcceptable_HasNoErrors(string docType, string docNum)
    {
        _validator.TestValidate(ClientBuilder.Dto(docType: docType, docNum: docNum)).ShouldNotHaveAnyValidationErrors();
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
        _validator.TestValidate(ClientBuilder.Dto(docType: docType, docNum: docNum))
            .ShouldHaveValidationErrorFor(x => x.DocNum)
            .WithErrorMessage("El NIF debe estar formado por 8 dígitos y 1 letra.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WhenDocNumIsMissing_ReportsOnlyThatItIsRequired(string? docNum)
    {
        var result = _validator.TestValidate(ClientBuilder.Dto(docNum: docNum));

        Assert.Equal("El número de documento es necesario.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Validate_WhenIdIsDefault_ReportsId()
    {
        _validator.TestValidate(ClientBuilder.Dto(id: 0))
            .ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("El Id del cliente es necesario.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void Validate_WhenEmailIsInvalid_ReportsEmail(string? email)
    {
        _validator.TestValidate(ClientBuilder.Dto(email: email)).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_WhenDocumentExceedsMaximumLengths_ReportsBothFields()
    {
        var result = _validator.TestValidate(
            ClientBuilder.Dto(docType: new string('x', 26), docNum: new string('1', 13)));

        result.ShouldHaveValidationErrorFor(x => x.DocType);
        result.ShouldHaveValidationErrorFor(x => x.DocNum);
    }
}
