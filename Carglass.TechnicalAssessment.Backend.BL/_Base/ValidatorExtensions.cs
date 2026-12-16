using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal static class ValidatorExtensions
{
    public static void EnsureValid<TDto>(this IValidator<TDto> validator, TDto item, string errorMessage)
    {
        var validationResult = validator.Validate(item);
        if (!validationResult.IsValid)
        {
            throw new EntityValidationException(errorMessage, validationResult.ToDictionary());
        }
    }
}
