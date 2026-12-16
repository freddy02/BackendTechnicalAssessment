using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Entities;
using Microsoft.Extensions.Options;

namespace Carglass.TechnicalAssessment.Backend.Api.Authentication;

public class ConfiguredUserRepository : IUserRepository
{
    private readonly IReadOnlyCollection<User> _users;

    public ConfiguredUserRepository(IOptions<CredentialsOptions> credentials)
    {
        _users = credentials.Value.Users;
    }

    public User? GetByUsername(string username)
    {
        return _users.FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
    }
}
