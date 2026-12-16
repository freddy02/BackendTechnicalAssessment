namespace Carglass.TechnicalAssessment.Backend.UnitTests;

public class MappingTests
{
    [Fact]
    public void Configuration_MapsEveryMember()
    {
        TestMapper.Configuration.AssertConfigurationIsValid();
    }
}
