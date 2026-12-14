namespace UniversiteDomain.DataAdapters;

public interface IUniversiteRoleRepository
{
    Task AddRoleAsync(string role);
}
