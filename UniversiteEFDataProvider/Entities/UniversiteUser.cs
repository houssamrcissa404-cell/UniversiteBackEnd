using Microsoft.AspNetCore.Identity;
using UniversiteDomain.Entities;
namespace UniversiteEFDataProvider.Entities;
public sealed class UniversiteUser : IdentityUser, IUniversiteUser
{
    [PersonalData] public long? EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; }
}
