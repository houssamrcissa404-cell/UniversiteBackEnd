using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Dtos.Securite;
using UniversiteDomain.UseCases.SecurityUseCases.Get;
using UniversiteRestApi.Securite;

namespace UniversiteRestApi.Controllers;

[ApiController, Route("api/[controller]")]
public sealed class AccountController(IRepositoryFactory factory, JwtOptions jwt) : ControllerBase
{
    [AllowAnonymous, HttpPost("login"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginDto login)
    {
        var users = factory.UniversiteUserRepository();
        var user = await new FindUniversiteUserByEmailUseCase(factory).ExecuteAsync(login.Email.Trim());
        if (user is null || !await users.CheckPasswordAsync(user, login.Password))
            return Unauthorized();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(jwt.Minutes);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, now, expires,
            new SigningCredentials(jwt.SigningKey, SecurityAlgorithms.HmacSha256));
        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc = expires });
    }
}
