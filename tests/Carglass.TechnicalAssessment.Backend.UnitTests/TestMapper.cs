using AutoMapper;

namespace Carglass.TechnicalAssessment.Backend.UnitTests;

internal static class TestMapper
{
    public static MapperConfiguration Configuration { get; } =
        new(x => x.AddMaps(typeof(BL.Module).Assembly));

    public static IMapper Create() => Configuration.CreateMapper();
}
