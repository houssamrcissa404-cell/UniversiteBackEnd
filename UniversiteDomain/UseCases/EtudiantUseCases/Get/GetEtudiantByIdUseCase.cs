using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public class GetEtudiantByIdUseCase(IRepositoryFactory repositoryFactory)
{
    public bool IsAuthorized(IEnumerable<string> roles, IUniversiteUser user, long id) => Roles.PeutLire(roles, user.EtudiantId, id);

    public Task<Etudiant?> ExecuteAsync(long id) => repositoryFactory.EtudiantRepository().FindAsync(id);
}
