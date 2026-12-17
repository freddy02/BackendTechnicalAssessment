using Autofac;
using FluentValidation;
using System.Reflection;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public class Module : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        RegisterValidators(builder);
        RegisterDocumentValidationStrategies(builder);
    }

    private static void RegisterValidators(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .AsClosedTypesOf(typeof(IValidator<>))
            .InstancePerDependency();
    }

    private static void RegisterDocumentValidationStrategies(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .AssignableTo<IDocumentValidationStrategy>()
            .As<IDocumentValidationStrategy>()
            .SingleInstance();
    }
}
