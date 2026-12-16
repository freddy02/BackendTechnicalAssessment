using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("El usuario es necesario.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("La contraseña es necesaria.");
    }
}
