using Microsoft.AspNetCore.Identity;
using UniversiteEFDataProvider.Entities;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Repositories;

namespace UniversiteEFDataProvider.RepositoryFactories;

public class RepositoryFactory(UniversiteDbContext context,
    RoleManager<UniversiteRole>? roles = null, UserManager<UniversiteUser>? users = null) : IRepositoryFactory
{
    private IEtudiantRepository? etudiants;
    private IParcoursRepository? parcours;
    private IUeRepository? ues;
    private INoteRepository? notes;

    public IEtudiantRepository EtudiantRepository() => etudiants ??= new EtudiantRepository(context);
    public IParcoursRepository ParcoursRepository() => parcours ??= new ParcoursRepository(context);
    public IUeRepository UeRepository() => ues ??= new UeRepository(context);
    public INoteRepository NoteRepository() => notes ??= new NoteRepository(context);

    public IUniversiteRoleRepository UniversiteRoleRepository() =>
        new UniversiteRoleRepository(roles ?? throw new InvalidOperationException("Identity non configuré."));
    public IUniversiteUserRepository UniversiteUserRepository() =>
        new UniversiteUserRepository(context, users ?? throw new InvalidOperationException("Identity non configuré."));

    public async Task<T> InTransactionAsync<T>(Func<Task<T>> action)
    {
        await using var tx = await context.Database.BeginTransactionAsync();
        var result = await action();
        await tx.CommitAsync();
        return result;
    }

    public Task EnsureCreatedAsync() => context.Database.EnsureCreatedAsync();
    public Task EnsureDeletedAsync() => context.Database.EnsureDeletedAsync();
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
