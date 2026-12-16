namespace Carglass.TechnicalAssessment.Backend.BL;

public sealed class EntityValidationException : BusinessException
{
    public EntityValidationException(string message, IDictionary<string, string[]> errors) : base(message)
    {
        Errors = errors;
    }

    public IDictionary<string, string[]> Errors { get; }
}
