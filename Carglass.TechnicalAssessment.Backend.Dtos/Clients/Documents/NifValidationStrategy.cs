using System.Text.RegularExpressions;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

public sealed class NifValidationStrategy : IDocumentValidationStrategy
{
    private static readonly Regex NifPattern = new(@"\A[0-9]{8}[A-Za-z]\z", RegexOptions.Compiled);

    public string DocType => "nif";

    public string ErrorMessage => "El NIF debe estar formado por 8 dígitos y 1 letra.";

    public bool IsValid(string docNum)
    {
        return NifPattern.IsMatch(docNum);
    }
}
