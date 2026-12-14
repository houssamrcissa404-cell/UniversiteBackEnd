using System.ComponentModel.DataAnnotations;

namespace UniversiteRestApi.Controllers;

public sealed record CreerEtudiantRequest(
    [Required, StringLength(64)] string NumEtud,
    [Required, StringLength(120)] string Nom,
    [Required, StringLength(120)] string Prenom,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)] string Password);
