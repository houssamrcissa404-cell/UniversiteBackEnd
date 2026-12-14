using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteRestApi.Securite;

public sealed record CompteConnecte(IUniversiteUser Utilisateur, IList<string> Roles)
{
    public static async Task<CompteConnecte?> LireAsync(ClaimsPrincipal principal, IRepositoryFactory factory)
    {
        if (principal.Identity?.IsAuthenticated != true ||
            principal.FindFirstValue(JwtRegisteredClaimNames.Sub) is not { } id)
            return null;
        var repository = factory.UniversiteUserRepository();
        return await repository.FindByIdAsync(id) is { } user
            ? new CompteConnecte(user, await repository.GetRolesAsync(user)) : null;
    }
}
