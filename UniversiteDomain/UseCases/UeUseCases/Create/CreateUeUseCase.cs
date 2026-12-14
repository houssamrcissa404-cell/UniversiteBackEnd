using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => UniversiteDomain.Entities.Roles.PeutGerer(roles);

    public Task<Ue> ExecuteAsync(string numeroUe, string intitule) =>
        ExecuteAsync(new Ue { NumeroUe = numeroUe, Intitule = intitule });

    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentException.ThrowIfNullOrWhiteSpace(ue.NumeroUe);
        if (string.IsNullOrWhiteSpace(ue.Intitule) || ue.Intitule.Trim().Length <= 3)
            throw new InvalidIntituleUeException("L’intitulé de l’UE doit dépasser trois caractères.");

        var repository = factory.UeRepository();
        var doublons = await repository.FindByConditionAsync(u => u.NumeroUe == ue.NumeroUe);
        if (doublons.Count > 0)
            throw new DuplicateNumeroUeException($"Le numéro d’UE {ue.NumeroUe} existe déjà.");

        var resultat = await repository.CreateAsync(ue);
        await factory.SaveChangesAsync();
        return resultat;
    }
}
