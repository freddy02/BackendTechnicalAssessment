namespace Carglass.TechnicalAssessment.Backend.BL;

public abstract class BusinessException : Exception
{
    protected BusinessException(string message) : base(message)
    { }
}
