namespace Carglass.TechnicalAssessment.Backend.BL;

public sealed class InvalidCredentialsException : BusinessException
{
    public InvalidCredentialsException() : base("Usuario o contraseña incorrectos.")
    { }
}
