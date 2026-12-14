namespace UniversiteDomain.DataAdapters.DataAdaptersFactory;

public interface IRepositoryFactory
{
    IEtudiantRepository EtudiantRepository();
    IParcoursRepository ParcoursRepository();
    IUeRepository UeRepository();
    INoteRepository NoteRepository();
    Task EnsureDeletedAsync();
    Task EnsureCreatedAsync();
    Task SaveChangesAsync();
}
