namespace UniversiteDomain.Entities;

public static class Roles
{
    public const string Scolarite = "Scolarite";
    public const string Responsable = "Responsable";
    public const string Etudiant = "Etudiant";
    public static bool PeutGerer(IEnumerable<string> roles) =>
        roles.Contains(Scolarite) || roles.Contains(Responsable);
    public static bool EstConnu(string role) => role is Scolarite or Responsable or Etudiant;
    public static bool PeutLire(IEnumerable<string> roles, long? etudiantConnecte, long id) =>
        PeutGerer(roles) || (roles.Contains(Etudiant) && etudiantConnecte == id);
}
