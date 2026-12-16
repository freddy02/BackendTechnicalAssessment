using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class AuthAppService : IAuthAppService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IValidator<LoginRequestDto> _loginValidator;
    private readonly ILogger<AuthAppService> _logger;

    public AuthAppService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenGenerator tokenGenerator,
        IValidator<LoginRequestDto> loginValidator,
        ILogger<AuthAppService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _loginValidator = loginValidator;
        _logger = logger;
    }

    public AccessTokenDto Login(LoginRequestDto request)
    {
        _loginValidator.EnsureValid(request, "Los datos de acceso no cumplen los requisitos de validación.");

        var user = _userRepository.GetByUsername(request.Username);
        if (user is null)
        {
            SpendSameTimeAsAVerification(request.Password);
            throw new InvalidCredentialsException();
        }

        if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            throw new InvalidCredentialsException();
        }

        _logger.LogInformation("Access token issued for {Username}", user.Username);
        return _tokenGenerator.Generate(user.Username);
    }

    private void SpendSameTimeAsAVerification(string password)
    {
        _passwordHasher.HashPassword(new User(), password);
    }
}
