using Autofac;
using Carglass.TechnicalAssessment.Backend.Dtos;
using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Validation;

public sealed class ValidatorRegistrationTests : IDisposable
{
    private readonly IContainer _container;

    public ValidatorRegistrationTests()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<Dtos.Module>();
        _container = builder.Build();
    }

    public static TheoryData<Type, Type> Validators()
    {
        var data = new TheoryData<Type, Type>();
        var validators = typeof(Dtos.Module).Assembly.GetTypes()
            .Where(x => x.IsClass && !x.IsAbstract)
            .SelectMany(x => x.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
                .Select(i => (Service: i, Implementation: x)));

        foreach (var (service, implementation) in validators)
        {
            data.Add(service, implementation);
        }

        return data;
    }

    public void Dispose() => _container.Dispose();

    [Theory]
    [MemberData(nameof(Validators))]
    public void EveryValidator_IsResolvedForItsDto(Type service, Type implementation)
    {
        Assert.IsType(implementation, _container.Resolve(service));
    }

    [Fact]
    public void Validators_CoverEveryDtoThatNeedsValidation()
    {
        Assert.IsType<ClientDtoValidator>(_container.Resolve<IValidator<ClientDto>>());
        Assert.IsType<ProductDtoValidator>(_container.Resolve<IValidator<ProductDto>>());
        Assert.IsType<LoginRequestDtoValidator>(_container.Resolve<IValidator<LoginRequestDto>>());
    }
}
