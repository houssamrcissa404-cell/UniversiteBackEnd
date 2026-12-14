using System.ComponentModel.DataAnnotations;

namespace UniversiteRestApi.Controllers;

public sealed record CreerEtudiantRequest(
    [Required, StringLength(64)] string NumEtud,
    [Required] string Nom,
    [Required] string Prenom,
    [Required, EmailAddress, StringLength(254)] string Email);
