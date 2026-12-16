using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public class ClientIMRepository : InMemoryRepository<Client>, IClientRepository
{
    public ClientIMRepository()
        : base(new Client
        {
            Id = 1,
            DocType = "nif",
            DocNum = "11223344E",
            Email = "eromani@sample.com",
            GivenName = "Enriqueta",
            FamilyName1 = "Romani",
            Phone = "668668668"
        })
    { }

    public Client? GetByDocNum(string docNum)
    {
        return GetAll().FirstOrDefault(x => string.Equals(x.DocNum, docNum, StringComparison.OrdinalIgnoreCase));
    }
}
