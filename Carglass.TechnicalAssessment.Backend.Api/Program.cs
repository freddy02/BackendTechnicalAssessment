using Autofac;
using Autofac.Extensions.DependencyInjection;
using Carglass.TechnicalAssessment.Backend.Api.Authentication;
using Carglass.TechnicalAssessment.Backend.Api.Middlewares;
using Carglass.TechnicalAssessment.Backend.Api.Serialization;
using Carglass.TechnicalAssessment.Backend.Api.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter()));
builder.Services
    .AddApiDocumentation()
    .AddJwtAndApiKeyAuthentication(builder.Configuration)
    .AddAutoMapper(typeof(Carglass.TechnicalAssessment.Backend.BL.Module).Assembly);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder
        .RegisterModule<Carglass.TechnicalAssessment.Backend.BL.Module>()
        .RegisterModule<Carglass.TechnicalAssessment.Backend.DL.Module>()
        .RegisterModule<Carglass.TechnicalAssessment.Backend.Dtos.Module>();
});

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>()
   .UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger()
       .UseSwaggerUI();
}

app.UseHttpsRedirection()
   .UseAuthentication()
   .UseAuthorization();

app.MapControllers();
app.Run();

public partial class Program { }
