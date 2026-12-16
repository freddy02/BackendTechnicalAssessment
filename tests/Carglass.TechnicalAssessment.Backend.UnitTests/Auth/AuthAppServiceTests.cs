using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Auth;

public class AuthAppServiceTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher<User> _passwordHasher = Substitute.For<IPasswordHasher<User>>();
    private readonly ITokenGenerator _tokenGenerator = Substitute.For<ITokenGenerator>();
    private readonly AuthAppService _authAppService;

    public AuthAppServiceTests()
    {
        _authAppService = new AuthAppService(
            _userRepository,
            _passwordHasher,
            _tokenGenerator,
            new LoginRequestDtoValidator(),
            NullLogger<AuthAppService>.Instance);
    }

    [Theory]
    [InlineData(PasswordVerificationResult.Success)]
    [InlineData(PasswordVerificationResult.SuccessRehashNeeded)]
    public void Login_WhenPasswordMatches_ReturnsGeneratedToken(PasswordVerificationResult verification)
    {
        var token = new AccessTokenDto();
        GivenUser(verification);
        _tokenGenerator.Generate("ada").Returns(token);

        Assert.Same(token, _authAppService.Login(Request()));
    }

    [Fact]
    public void Login_WhenPasswordDoesNotMatch_ThrowsAndDoesNotGenerateToken()
    {
        GivenUser(PasswordVerificationResult.Failed);

        Assert.Throws<InvalidCredentialsException>(() => _authAppService.Login(Request()));

        Assert.Empty(_tokenGenerator.ReceivedCalls());
    }

    [Fact]
    public void Login_WhenUserIsUnknown_ThrowsAndDoesNotGenerateToken()
    {
        Assert.Throws<InvalidCredentialsException>(() => _authAppService.Login(Request()));

        Assert.Empty(_tokenGenerator.ReceivedCalls());
    }

    [Theory]
    [InlineData("", "password", "Username")]
    [InlineData("ada", null, "Password")]
    public void Login_WhenFieldIsMissing_ReportsIt(string username, string? password, string field)
    {
        var exception = Assert.Throws<EntityValidationException>(
            () => _authAppService.Login(new LoginRequestDto { Username = username, Password = password }));

        Assert.Contains(field, exception.Errors.Keys);
    }

    private static LoginRequestDto Request() => new() { Username = "ada", Password = "password" };

    private void GivenUser(PasswordVerificationResult verification)
    {
        var user = new User { Username = "ada", PasswordHash = "hash" };
        _userRepository.GetByUsername("ada").Returns(user);
        _passwordHasher.VerifyHashedPassword(user, "hash", "password").Returns(verification);
    }
}
