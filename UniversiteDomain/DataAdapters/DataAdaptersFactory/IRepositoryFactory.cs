namespace UniversiteDomain.DataAdapters.DataAdaptersFactory;

public interface IRepositoryFactory
{
    IEtudiantRepository EtudiantRepository();
    IParcoursRepository ParcoursRepository();
    IUeRepository UeRepository();
    INoteRepository NoteRepository();
    IUniversiteRoleRepository UniversiteRoleRepository();
    IUniversiteUserRepository UniversiteUserRepository();
    Task<T> InTransactionAsync<T>(Func<Task<T>> action);
    Task EnsureDeletedAsync();
    Task EnsureCreatedAsync();
    Task SaveChangesAsync();
}
