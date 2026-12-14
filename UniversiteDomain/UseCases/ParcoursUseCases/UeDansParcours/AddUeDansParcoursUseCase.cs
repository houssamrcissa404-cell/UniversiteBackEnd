using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

public class AddUeDansParcoursUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => UniversiteDomain.Entities.Roles.PeutGerer(roles);

    public Task<Parcours> ExecuteAsync(Parcours parcours, Ue ue) =>
        ExecuteAsync(parcours.Id, ue.Id);

    public Task<Parcours> ExecuteAsync(Parcours parcours, List<Ue> elements) =>
        ExecuteAsync(parcours.Id, elements.Select(element => element.Id).ToArray());

    public Task<Parcours> ExecuteAsync(long idParcours, long idUe) =>
        AjouterAsync(idParcours, [idUe], ajoutSimple: true);

    public Task<Parcours> ExecuteAsync(long idParcours, long[] ids) =>
        AjouterAsync(idParcours, ids, ajoutSimple: false);

    private async Task<Parcours> AjouterAsync(long idParcours, long[] ids, bool ajoutSimple)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Length == 0)
            throw new ArgumentException("La liste est vide.", nameof(ids));
        if (ids.Distinct().Count() != ids.Length)
            throw new UeAlreadyInParcoursException("La liste contient un doublon.");

        var repository = factory.ParcoursRepository();
        var parcours = (await repository.FindByConditionAsync(p => p.Id == idParcours)).SingleOrDefault()
            ?? throw new ParcoursNotFoundException($"Parcours {idParcours} introuvable.");
        var elements = factory.UeRepository();
        foreach (var id in ids)
        {
            var ue = (await elements.FindByConditionAsync(x => x.Id == id)).SingleOrDefault()
                ?? throw new UeNotFoundException($"Identifiant {id} introuvable.");
            if (parcours.UesEnseignees.Any(e => e.Id == id))
                throw new UeAlreadyInParcoursException($"L’élément {id} est déjà associé à ce parcours.");
        }

        // L’écriture n’est demandée qu’après validation de toute la liste.
        var resultat = ajoutSimple
            ? await repository.AddUeAsync(idParcours, ids[0])
            : await repository.AddUeAsync(idParcours, ids);
        await factory.SaveChangesAsync();
        return resultat;
    }
}
