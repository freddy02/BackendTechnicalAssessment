using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public class ClientDtoValidator : AbstractValidator<ClientDto>
{
    private readonly IReadOnlyDictionary<string, IDocumentValidationStrategy> _documentStrategies;

    public ClientDtoValidator(IEnumerable<IDocumentValidationStrategy> documentStrategies)
    {
        _documentStrategies = documentStrategies.ToDictionary(x => x.DocType, StringComparer.OrdinalIgnoreCase);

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
            .Custom(ValidateDocumentFormat)
            .When(x => !string.IsNullOrWhiteSpace(x.DocNum));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("El email es necesario.")
            .EmailAddress()
            .WithMessage("El email no cumple el formato adecuado.");
    }

    private void ValidateDocumentFormat(string docNum, ValidationContext<ClientDto> context)
    {
        var docType = context.InstanceToValidate.DocType;
        if (docType is not null
            && _documentStrategies.TryGetValue(docType, out var strategy)
            && !strategy.IsValid(docNum))
        {
            context.AddFailure(strategy.ErrorMessage);
        }
    }
}
