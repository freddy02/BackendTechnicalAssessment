using System.Text;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Carglass.TechnicalAssessment.Backend.Api.Authentication;

public static class AuthenticationServiceCollectionExtensions
{
    private const string JwtOrApiKeyScheme = "JwtOrApiKey";

    public static IServiceCollection AddJwtAndApiKeyAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CredentialsOptions>()
            .Bind(configuration.GetSection(CredentialsOptions.SectionName))
            .Validate(
                x => x.ApiKeys.All(apiKey => apiKey.Key.Length >= CredentialsOptions.MinimumApiKeyLength),
                $"API keys must have at least {CredentialsOptions.MinimumApiKeyLength} characters.")
            .Validate(
                x => x.Users.All(user => !string.IsNullOrEmpty(user.Username) && !string.IsNullOrEmpty(user.PasswordHash)),
                "Users must have a username and a password hash.")
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton<IUserRepository, ConfiguredUserRepository>();
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        services.AddAuthentication(JwtOrApiKeyScheme)
            .AddPolicyScheme(JwtOrApiKeyScheme, JwtOrApiKeyScheme, options =>
                options.ForwardDefaultSelector = context =>
                    context.Request.Headers.ContainsKey(ApiKeyAuthenticationHandler.HeaderName)
                        ? ApiKeyAuthenticationHandler.SchemeName
                        : JwtBearerDefaults.AuthenticationScheme)
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationHandler.SchemeName, null)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
                bearer.TokenValidationParameters = jwt.Value.CreateValidationParameters());

        return services.AddAuthorization(options =>
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
    }

    internal static SecurityKey CreateSecurityKey(this JwtOptions options)
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey));
    }

    private static TokenValidationParameters CreateValidationParameters(this JwtOptions options) => new()
    {
        ValidIssuer = options.Issuer,
        ValidAudience = options.Audience,
        IssuerSigningKey = options.CreateSecurityKey(),
        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
        ClockSkew = TimeSpan.FromSeconds(30)
    };
}
