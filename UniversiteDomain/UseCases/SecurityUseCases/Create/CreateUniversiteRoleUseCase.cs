using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
namespace UniversiteDomain.UseCases.SecurityUseCases.Create;

public sealed class CreateUniversiteRoleUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => Roles.PeutGerer(roles);
    public Task ExecuteAsync(string role)
    {
        if (!Roles.EstConnu(role))
            throw new ArgumentOutOfRangeException(nameof(role));
        return factory.UniversiteRoleRepository().AddRoleAsync(role);
    }
}
