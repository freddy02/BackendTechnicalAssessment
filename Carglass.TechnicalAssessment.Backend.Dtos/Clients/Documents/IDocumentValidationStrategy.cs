namespace Carglass.TechnicalAssessment.Backend.Dtos;

public interface IDocumentValidationStrategy
{
    string DocType { get; }
    string ErrorMessage { get; }
    bool IsValid(string docNum);
}
