using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
namespace UniversiteDomain.UseCases.SecurityUseCases.Create;

public sealed class CreateUniversiteUserUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => Roles.PeutGerer(roles);
    public async Task<IUniversiteUser> ExecuteAsync(string email, string userName, string password, string role, Etudiant? etudiant)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        if (!Roles.EstConnu(role) || ((role == Roles.Etudiant) != (etudiant is not null)))
            throw new ArgumentException("Le lien étudiant doit correspondre au rôle.");
        if (etudiant is not null && await factory.EtudiantRepository().FindAsync(etudiant.Id) is null)
            throw new ArgumentException("Étudiant introuvable.");
        return await factory.UniversiteUserRepository().AddUserAsync(userName, email, password, role, etudiant);
    }
}
