using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.DL.Repositories;

public interface IUserRepository
{
    User? GetByUsername(string username);
}
