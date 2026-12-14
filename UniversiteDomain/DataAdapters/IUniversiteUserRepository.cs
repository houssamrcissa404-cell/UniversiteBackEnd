using UniversiteDomain.Entities;
namespace UniversiteDomain.DataAdapters;

public interface IUniversiteUserRepository
{
    Task<IUniversiteUser> AddUserAsync(string login, string email, string password, string role, Etudiant? etudiant);
    Task<IUniversiteUser?> FindByEmailAsync(string email);
    Task<IUniversiteUser?> FindByIdAsync(string id);
    Task<IList<string>> GetRolesAsync(IUniversiteUser user);
    Task<bool> IsInRoleAsync(string email, string role);
    Task<bool> CheckPasswordAsync(IUniversiteUser user, string password);
}
