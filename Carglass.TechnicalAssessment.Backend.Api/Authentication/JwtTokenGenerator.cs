using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Carglass.TechnicalAssessment.Backend.Api.Authentication;

public class JwtTokenGenerator : ITokenGenerator
{
    private readonly JwtOptions _options;

    public JwtTokenGenerator(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public AccessTokenDto Generate(string username)
    {
        var lifetime = TimeSpan.FromMinutes(_options.ExpirationMinutes);
        var issuedAt = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            },
            issuedAt,
            issuedAt.Add(lifetime),
            new SigningCredentials(_options.CreateSecurityKey(), SecurityAlgorithms.HmacSha256));

        return new AccessTokenDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            TokenType = JwtBearerDefaults.AuthenticationScheme,
            ExpiresIn = (int)lifetime.TotalSeconds
        };
    }
}
