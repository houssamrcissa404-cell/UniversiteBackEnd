using UniversiteDomain.Entities;
namespace UniversiteDomain.Dtos;

public sealed record UeDto(long Id, string NumeroUe, string Intitule);
public sealed record ParcoursDto(long Id, string NomParcours, int AnneeFormation);
public sealed record NoteAvecUeDto(long EtudiantId, long UeId, UeDto UeDto, decimal Valeur);
public sealed record EtudiantCompletDto(long Id, string NumEtud, string Nom, string Prenom, string Email,
    ParcoursDto? ParcoursSuivi, IReadOnlyList<NoteAvecUeDto> NotesObtenues)
{
    public static EtudiantCompletDto FromEntity(Etudiant e) => new(e.Id, e.NumEtud, e.Nom, e.Prenom, e.Email,
        e.ParcoursSuivi is { } p ? new ParcoursDto(p.Id, p.NomParcours, p.AnneeFormation) : null,
        e.NotesObtenues.OrderBy(n => n.UeId).Select(n => new NoteAvecUeDto(n.EtudiantId, n.UeId,
            new UeDto(n.Ue!.Id, n.Ue.NumeroUe, n.Ue.Intitule), n.Valeur)).ToArray());
}
