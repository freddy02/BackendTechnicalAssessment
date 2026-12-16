namespace Carglass.TechnicalAssessment.Backend.BL;

public sealed class EntityNotFoundException : BusinessException
{
    public EntityNotFoundException(string message) : base(message)
    { }
}
