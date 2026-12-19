using System.Security.Claims;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.Features.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(LoginUseCase loginUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Autentica al usuario mediante el caso de uso LoginUseCase y retorna el token JWT firmado.
    [HttpPost("login")]
    [AllowAnonymous]
    [EndpointSummary("Iniciar sesión y obtener token JWT")]
    [EndpointDescription("Valida las credenciales del usuario contra la base de datos (hash PBKDF2-SHA256) y retorna un token JWT firmado junto con su fecha de expiración. Copia el campo 'accessToken' y pégalo en el botón 'Authorize' de Swagger.")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await loginUseCase.ExecuteAsync(request, cancellationToken);
        return Ok(response);
    }

    // 🔹 [Oscar Herrera] Endpoint protegido con Bearer JWT que extrae y retorna los claims del usuario autenticado.
    [HttpGet("me")]
    [Authorize]
    [EndpointSummary("Consultar usuario autenticado")]
    [EndpointDescription("Endpoint protegido mediante Bearer JWT. Retorna los claims del usuario actual (200 OK) si el token es válido, o HTTP 401 Unauthorized si el token está ausente, es inválido o expiró.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Username = User.Identity?.Name ?? User.FindFirstValue("unique_name"),
            NombreCompleto = User.FindFirstValue(ClaimTypes.Name),
            Rol = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}
