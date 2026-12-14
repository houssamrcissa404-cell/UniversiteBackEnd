using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.Create;

public class CreateParcoursUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => UniversiteDomain.Entities.Roles.PeutGerer(roles);

    public Task<Parcours> ExecuteAsync(string nomParcours, int anneeFormation) =>
        ExecuteAsync(new Parcours { NomParcours = nomParcours, AnneeFormation = anneeFormation });

    public async Task<Parcours> ExecuteAsync(Parcours parcours)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(parcours);
        if (string.IsNullOrWhiteSpace(parcours.NomParcours))
            throw new InvalidNomParcoursException("Le nom du parcours est obligatoire.");

        var repository = factory.ParcoursRepository();
        var doublons = await repository.FindByConditionAsync(p =>
            p.NomParcours == parcours.NomParcours && p.AnneeFormation == parcours.AnneeFormation);
        if (doublons.Count > 0)
            throw new DuplicateParcoursException("Ce parcours existe déjà pour cette année.");

        var resultat = await repository.CreateAsync(parcours);
        await factory.SaveChangesAsync();
        return resultat;
    }
}
