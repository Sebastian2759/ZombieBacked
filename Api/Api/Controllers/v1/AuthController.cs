using Api.Authentication;
using Application.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/auth")]
[AllowAnonymous]
public sealed class AuthController(IJwtTokenGenerator jwtGenerator) : ApiControllerBase
{
    // -----------------------------------------------------------------------
    // ⚠️  DEMO: credenciales quemadas — solo para desarrollo / plantilla.
    //     En producción: validar contra BD (ASP.NET Identity / tabla Users).
    // -----------------------------------------------------------------------
    private static readonly (string Username, string Password, string[] Roles)[] DemoUsers =
    [
        ("admin",    "Admin123!", ["Admin", "Defensor"]),
        ("defensor", "Def123!",   ["Defensor"]),
    ];

    /// <summary>
    /// Genera un token JWT para uso en el header Authorization: Bearer {token}.
    /// </summary>
    /// <remarks>
    /// Usuarios demo disponibles:
    /// - admin / Admin123!  → roles: Admin, User
    /// - usuario / User123! → roles: User
    /// </remarks>
    [HttpPost("token")]
    [ProducesResponseType(typeof(ResponseBase<TokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseBase<TokenResponse>), StatusCodes.Status401Unauthorized)]
    public IActionResult Token([FromBody] LoginRequest request)
    {
        var match = DemoUsers.FirstOrDefault(u =>
            u.Username == request.Username &&
            u.Password == request.Password);

        if (match == default)
            return Unauthorized(ResponseBase<TokenResponse>.BadRequest("Credenciales inválidas."));

        var token = jwtGenerator.GenerateToken(
            userId:   Guid.NewGuid().ToString(),
            username: match.Username,
            roles:    match.Roles);

        return Ok(ResponseBase<TokenResponse>.Ok(
            new TokenResponse(token, "Bearer"),
            "Token generado correctamente."));
    }
}

public sealed record LoginRequest(string Username, string Password);
public sealed record TokenResponse(string AccessToken, string TokenType);
