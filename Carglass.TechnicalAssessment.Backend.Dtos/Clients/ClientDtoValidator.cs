using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public class ClientDtoValidator : AbstractValidator<ClientDto>
{
    private const string NifDocType = "nif";
    private const string NifPattern = @"\A[0-9]{8}[A-Za-z]\z";

    public ClientDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(default(int))
            .WithMessage("El Id del cliente es necesario.");

        RuleFor(x => x.DocType)
            .NotEmpty()
            .WithMessage("El tipo de documento es necesario.")
            .MaximumLength(25)
            .WithMessage("El tipo de documento tiene una longitud máxima de 25 caracteres.");

        RuleFor(x => x.DocNum)
            .NotEmpty()
            .WithMessage("El número de documento es necesario.")
            .MaximumLength(12)
            .WithMessage("El número de documento tiene una longitud máxima de 12 caracteres.");

        RuleFor(x => x.DocNum)
            .Matches(NifPattern)
            .WithMessage("El NIF debe estar formado por 8 dígitos y 1 letra.")
            .When(x => IsNif(x) && !string.IsNullOrWhiteSpace(x.DocNum));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("El email es necesario.")
            .EmailAddress()
            .WithMessage("El email no cumple el formato adecuado.");
    }

    private static bool IsNif(ClientDto client)
    {
        return string.Equals(client.DocType, NifDocType, StringComparison.OrdinalIgnoreCase);
    }
}
