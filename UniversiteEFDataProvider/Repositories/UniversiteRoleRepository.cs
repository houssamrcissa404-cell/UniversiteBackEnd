using Microsoft.AspNetCore.Identity;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Exceptions;
using UniversiteEFDataProvider.Entities;
namespace UniversiteEFDataProvider.Repositories;

public sealed class UniversiteRoleRepository(RoleManager<UniversiteRole> manager) : IUniversiteRoleRepository
{
    public async Task AddRoleAsync(string role)
    {
        if (await manager.RoleExistsAsync(role)) return;
        var result = await manager.CreateAsync(new UniversiteRole { Name = role });
        if (!result.Succeeded && !await manager.RoleExistsAsync(role))
            throw new CompteException("Création du rôle impossible.");
    }
}
