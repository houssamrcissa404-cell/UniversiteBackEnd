namespace UniversiteDomain.Entities;

public interface IUniversiteUser
{
    string Id { get; }
    string? Email { get; }
    long? EtudiantId { get; set; }
    Etudiant? Etudiant { get; set; }
}
