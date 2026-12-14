using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public class GetEtudiantByIdUseCase(IRepositoryFactory repositoryFactory)
{
    public Task<Etudiant?> ExecuteAsync(long id) => repositoryFactory.EtudiantRepository().FindAsync(id);
}
