using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

public class AddEtudiantDansParcoursUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => UniversiteDomain.Entities.Roles.PeutGerer(roles);

    public Task<Parcours> ExecuteAsync(Parcours parcours, Etudiant etudiant) =>
        ExecuteAsync(parcours.Id, etudiant.Id);

    public Task<Parcours> ExecuteAsync(Parcours parcours, List<Etudiant> elements) =>
        ExecuteAsync(parcours.Id, elements.Select(element => element.Id).ToArray());

    public Task<Parcours> ExecuteAsync(long idParcours, long idEtudiant) =>
        AjouterAsync(idParcours, [idEtudiant], ajoutSimple: true);

    public Task<Parcours> ExecuteAsync(long idParcours, long[] ids) =>
        AjouterAsync(idParcours, ids, ajoutSimple: false);

    private async Task<Parcours> AjouterAsync(long idParcours, long[] ids, bool ajoutSimple)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Length == 0)
            throw new ArgumentException("La liste est vide.", nameof(ids));
        if (ids.Distinct().Count() != ids.Length)
            throw new EtudiantAlreadyInscritException("La liste contient un doublon.");

        var repository = factory.ParcoursRepository();
        var parcours = (await repository.FindByConditionAsync(p => p.Id == idParcours)).SingleOrDefault()
            ?? throw new ParcoursNotFoundException($"Parcours {idParcours} introuvable.");
        var elements = factory.EtudiantRepository();
        foreach (var id in ids)
        {
            var etudiant = (await elements.FindByConditionAsync(x => x.Id == id)).SingleOrDefault()
                ?? throw new EtudiantNotFoundException($"Identifiant {id} introuvable.");
            if (parcours.Inscrits.Any(e => e.Id == id) || etudiant.ParcoursSuivi is not null)
                throw new EtudiantAlreadyInscritException($"L’élément {id} est déjà associé à un parcours.");
        }

        // L’écriture n’est demandée qu’après validation de toute la liste.
        var resultat = ajoutSimple
            ? await repository.AddEtudiantAsync(idParcours, ids[0])
            : await repository.AddEtudiantAsync(idParcours, ids);
        await factory.SaveChangesAsync();
        return resultat;
    }
}
