using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
namespace UniversiteDomain.UseCases.SecurityUseCases.Get;

public sealed class IsInRoleUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles, string? emailConnecte, string email) =>
        new FindUniversiteUserByEmailUseCase(factory).IsAuthorized(roles, emailConnecte, email);
    public Task<bool> ExecuteAsync(string email, string role) => factory.UniversiteUserRepository().IsInRoleAsync(email, role);
}
