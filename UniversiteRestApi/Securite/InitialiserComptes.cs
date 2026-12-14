using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.SecurityUseCases.Create;

namespace UniversiteRestApi.Securite;
public static class InitialiserComptes
{
    public static async Task RolesAsync(IRepositoryFactory factory)
    {
        var uc = new CreateUniversiteRoleUseCase(factory);
        foreach (var role in new[] { Roles.Responsable, Roles.Scolarite, Roles.Etudiant })
            await uc.ExecuteAsync(role);
    }

    public static async Task ResponsableAsync(IRepositoryFactory factory, string email, string password)
    {
        if (await factory.UniversiteUserRepository().FindByEmailAsync(email) is null)
            await new CreateUniversiteUserUseCase(factory).ExecuteAsync(email, email, password, Roles.Responsable, null);
    }

    public static async Task DemoAsync(IRepositoryFactory factory, string password)
    {
        var users = factory.UniversiteUserRepository();
        var uc = new CreateUniversiteUserUseCase(factory);
        await ResponsableAsync(factory, "responsable@example.test", password);
        const string scolarite = "scolarite@example.test";
        if (await users.FindByEmailAsync(scolarite) is null)
            await uc.ExecuteAsync(scolarite, scolarite, password, Roles.Scolarite, null);

        for (int i = 1; i <= 6; i++)
        {
            var code = $"DEMO-ETU-{i:00}";
            var email = $"etudiant{i:00}@example.test";
            var e = (await factory.EtudiantRepository().FindByConditionAsync(x => x.NumEtud == code && x.Email == email)).Single();
            if (await users.FindByEmailAsync(email) is null)
                await uc.ExecuteAsync(email, email, password, Roles.Etudiant, e);
        }
    }
}
