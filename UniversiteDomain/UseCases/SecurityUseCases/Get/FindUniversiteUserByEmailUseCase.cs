using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
namespace UniversiteDomain.UseCases.SecurityUseCases.Get;

public sealed class FindUniversiteUserByEmailUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles, string? emailConnecte, string email) =>
        Roles.PeutGerer(roles) || (roles.Contains(Roles.Etudiant) &&
            string.Equals(emailConnecte, email, StringComparison.OrdinalIgnoreCase));
    public Task<IUniversiteUser?> ExecuteAsync(string email) => factory.UniversiteUserRepository().FindByEmailAsync(email);
}
