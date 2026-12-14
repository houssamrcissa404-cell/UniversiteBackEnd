using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Dtos;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.EtudiantUseCases.Get;
using UniversiteDomain.UseCases.SecurityUseCases.Create;
using UniversiteRestApi.Securite;

namespace UniversiteRestApi.Controllers;

[Authorize, ApiController, Route("api/[controller]")]
public class EtudiantController(IRepositoryFactory factory) : ControllerBase
{
    [HttpGet("{id:long}")]
    [ProducesResponseType<EtudiantDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<EtudiantDto>> GetUnEtudiant(long id)
    {
        if (await CompteConnecte.LireAsync(User, factory) is not { } compte) return Unauthorized();
        var uc = new GetEtudiantByIdUseCase(factory);
        if (!uc.IsAuthorized(compte.Roles, compte.Utilisateur, id)) return Forbid();
        var etudiant = await uc.ExecuteAsync(id);
        return etudiant is null ? NotFound() : Ok(EtudiantDto.FromEntity(etudiant));
    }

    [HttpGet("complet/{id:long}")]
    [ProducesResponseType<EtudiantCompletDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<EtudiantCompletDto>> GetUnEtudiantComplet(long id)
    {
        if (await CompteConnecte.LireAsync(User, factory) is not { } compte) return Unauthorized();
        var uc = new GetEtudiantCompletUseCase(factory);
        if (!uc.IsAuthorized(compte.Roles, compte.Utilisateur, id)) return Forbid();
        var etudiant = await uc.ExecuteAsync(id);
        return etudiant is null ? NotFound() : Ok(EtudiantCompletDto.FromEntity(etudiant));
    }

    [HttpPost]
    [ProducesResponseType<EtudiantDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EtudiantDto>> PostAsync([FromBody] CreerEtudiantRequest request)
    {
        if (await CompteConnecte.LireAsync(User, factory) is not { } compte) return Unauthorized();
        var etudiants = new CreateEtudiantUseCase(factory);
        var comptes = new CreateUniversiteUserUseCase(factory);
        if (!etudiants.IsAuthorized(compte.Roles) || !comptes.IsAuthorized(compte.Roles)) return Forbid();
        try
        {
            var dto = await factory.InTransactionAsync(async () =>
            {
                var etudiant = await etudiants.ExecuteAsync(request.NumEtud, request.Nom, request.Prenom, request.Email);
                await comptes.ExecuteAsync(etudiant.Email, etudiant.Email, request.Password, Roles.Etudiant, etudiant);
                return EtudiantDto.FromEntity(etudiant);
            });
            return CreatedAtAction(nameof(GetUnEtudiant), new { id = dto.Id }, dto);
        }
        catch (Exception ex) when (ex is DuplicateNumEtudException or DuplicateEmailException
                                   or InvalidEmailException or InvalidNomEtudiantException or CompteException)
        {
            var champ = ex switch
            {
                DuplicateNumEtudException => nameof(request.NumEtud),
                InvalidNomEtudiantException => nameof(request.Nom),
                CompteException => "Compte",
                _ => nameof(request.Email)
            };
            ModelState.AddModelError(champ, ex.Message);
            return ValidationProblem();
        }
    }
}
