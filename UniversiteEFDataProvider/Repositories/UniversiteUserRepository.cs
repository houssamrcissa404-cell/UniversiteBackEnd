using Microsoft.AspNetCore.Identity;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Entities;
namespace UniversiteEFDataProvider.Repositories;

public sealed class UniversiteUserRepository(UniversiteDbContext context, UserManager<UniversiteUser> manager)
    : IUniversiteUserRepository
{
    public async Task<IUniversiteUser> AddUserAsync(string login, string email, string password, string role, Etudiant? etudiant)
    {
        await using var tx = context.Database.CurrentTransaction is null
            ? await context.Database.BeginTransactionAsync() : null;
        var user = new UniversiteUser { UserName = login, Email = email, EtudiantId = etudiant?.Id };
        var created = await manager.CreateAsync(user, password);
        if (!created.Succeeded) throw new CompteException("Compte refusé : identifiant déjà utilisé ou mot de passe non conforme.");
        var assigned = await manager.AddToRoleAsync(user, role);
        if (!assigned.Succeeded) throw new CompteException("Attribution du rôle impossible.");
        if (tx is not null) await tx.CommitAsync();
        return user;
    }

    public async Task<IUniversiteUser?> FindByEmailAsync(string email) => await manager.FindByEmailAsync(email);
    public async Task<IUniversiteUser?> FindByIdAsync(string id) => await manager.FindByIdAsync(id);
    public Task<IList<string>> GetRolesAsync(IUniversiteUser user) => manager.GetRolesAsync((UniversiteUser)user);
    public async Task<bool> IsInRoleAsync(string email, string role) =>
        await manager.FindByEmailAsync(email) is { } user && await manager.IsInRoleAsync(user, role);

    public async Task<bool> CheckPasswordAsync(IUniversiteUser user, string password)
    {
        var account = (UniversiteUser)user;
        if (await manager.IsLockedOutAsync(account)) return false;
        if (!await manager.CheckPasswordAsync(account, password))
        {
            await manager.AccessFailedAsync(account);
            return false;
        }
        return (await manager.ResetAccessFailedCountAsync(account)).Succeeded;
    }
}
