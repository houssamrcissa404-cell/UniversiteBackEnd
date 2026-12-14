using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

public class CreateNoteUseCase(IRepositoryFactory factory)
{
    public bool IsAuthorized(IEnumerable<string> roles) => UniversiteDomain.Entities.Roles.PeutGerer(roles);

    public async Task<Note> ExecuteAsync(long idEtudiant, long idUe, decimal valeur)
    {
        ArgumentNullException.ThrowIfNull(factory);
        if (valeur is < 0 or > 20)
            throw new InvalidNoteException("La note doit être comprise entre 0 et 20.");

        var etudiant = await factory.EtudiantRepository().FindAsync(idEtudiant)
            ?? throw new EtudiantNotFoundException($"Étudiant {idEtudiant} introuvable.");
        var ue = await factory.UeRepository().FindAsync(idUe)
            ?? throw new UeNotFoundException($"UE {idUe} introuvable.");
        if (etudiant.ParcoursSuivi?.UesEnseignees.Any(u => u.Id == idUe) != true)
            throw new UeHorsParcoursException("L’UE ne fait pas partie du parcours de l’étudiant.");

        var repository = factory.NoteRepository();
        var notes = await repository.FindByConditionAsync(n => n.EtudiantId == idEtudiant && n.UeId == idUe);
        if (notes.Count > 0)
            throw new DuplicateNoteException("Cet étudiant a déjà une note dans cette UE.");

        var note = await repository.CreateAsync(new Note
        {
            EtudiantId = idEtudiant, UeId = idUe, Valeur = valeur, Etudiant = etudiant, Ue = ue
        });
        await factory.SaveChangesAsync();
        return note;
    }
}
