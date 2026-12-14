using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Repositories;

namespace UniversiteEFDataProvider.RepositoryFactories;

public class RepositoryFactory(UniversiteDbContext context) : IRepositoryFactory
{
    private IEtudiantRepository? etudiants;
    private IParcoursRepository? parcours;
    private IUeRepository? ues;
    private INoteRepository? notes;

    public IEtudiantRepository EtudiantRepository() => etudiants ??= new EtudiantRepository(context);
    public IParcoursRepository ParcoursRepository() => parcours ??= new ParcoursRepository(context);
    public IUeRepository UeRepository() => ues ??= new UeRepository(context);
    public INoteRepository NoteRepository() => notes ??= new NoteRepository(context);

    public Task EnsureCreatedAsync() => context.Database.EnsureCreatedAsync();
    public Task EnsureDeletedAsync() => context.Database.EnsureDeletedAsync();
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
