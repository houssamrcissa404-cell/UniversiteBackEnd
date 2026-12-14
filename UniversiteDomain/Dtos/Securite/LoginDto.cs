using System.ComponentModel.DataAnnotations;
namespace UniversiteDomain.Dtos.Securite;

public sealed record LoginDto([Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);
