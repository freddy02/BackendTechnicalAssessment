using Carglass.TechnicalAssessment.Backend.Api.Authentication;
using Carglass.TechnicalAssessment.Backend.Api.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Carglass.TechnicalAssessment.Backend.Api.Swagger;

public static class SwaggerServiceCollectionExtensions
{
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        return services.AddEndpointsApiExplorer().AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Carglass Backend API", Version = "v1" });
            options.MapType<DateTime>(() => new OpenApiSchema
            {
                Type = "string",
                Description = DateTimeJsonConverter.Format,
                Example = new OpenApiString("2019-01-09 14:26:17")
            });

            AddSecurity(options, JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });
            AddSecurity(options, ApiKeyAuthenticationHandler.SchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Name = ApiKeyAuthenticationHandler.HeaderName
            });
        });
    }

    private static void AddSecurity(SwaggerGenOptions options, string name, OpenApiSecurityScheme scheme)
    {
        options.AddSecurityDefinition(name, scheme);
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = name }
            }] = Array.Empty<string>()
        });
    }
}
