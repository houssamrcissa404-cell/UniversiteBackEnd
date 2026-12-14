using UniversiteDomain.Entities;

namespace UniversiteDomain.Dtos;

public sealed record EtudiantDto(long Id, string NumEtud, string Nom, string Prenom, string Email)
{
    public static EtudiantDto FromEntity(Etudiant etudiant) =>
        new(etudiant.Id, etudiant.NumEtud, etudiant.Nom, etudiant.Prenom, etudiant.Email);
}
