namespace Carglass.TechnicalAssessment.Backend.BL;

public sealed class EntityConflictException : BusinessException
{
    public EntityConflictException(string message) : base(message)
    { }
}
