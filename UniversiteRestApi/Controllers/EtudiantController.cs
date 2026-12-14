using Microsoft.AspNetCore.Mvc;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Dtos;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;
using UniversiteDomain.UseCases.EtudiantUseCases.Get;

namespace UniversiteRestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class
    EtudiantController(IRepositoryFactory repositoryFactory) : ControllerBase
{
    [HttpGet("{id:long}")]
    [ProducesResponseType<EtudiantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EtudiantDto>> GetUnEtudiant(long id)
    {
        var etudiant = await new GetEtudiantByIdUseCase(repositoryFactory).ExecuteAsync(id);
        return etudiant is null ? NotFound() : Ok(EtudiantDto.FromEntity(etudiant));
    }

    [HttpPost]
    [ProducesResponseType<EtudiantDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EtudiantDto>> PostAsync([FromBody] CreerEtudiantRequest request)
    {
        try
        {
            var etudiant = await new CreateEtudiantUseCase(repositoryFactory)
                .ExecuteAsync(request.NumEtud, request.Nom, request.Prenom, request.Email);
            var dto = EtudiantDto.FromEntity(etudiant);
            return CreatedAtAction(nameof(GetUnEtudiant), new { id = dto.Id }, dto);
        }
        catch (Exception ex) when (ex is DuplicateNumEtudException or DuplicateEmailException
                                   or InvalidEmailException or InvalidNomEtudiantException)
        {
            var champ = ex switch
            {
                DuplicateNumEtudException => nameof(request.NumEtud),
                InvalidNomEtudiantException => nameof(request.Nom),
                _ => nameof(request.Email)
            };
            ModelState.AddModelError(champ, ex.Message);
            return ValidationProblem();
        }
    }
}
