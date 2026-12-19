using System.ComponentModel.DataAnnotations;

namespace Logistics.Application.DTOs.Auth;

public sealed record LoginRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MinLength(3, ErrorMessage = "El usuario debe tener al menos 3 caracteres.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; init; } = string.Empty;
}

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc,
    string Username,
    string NombreCompleto,
    string Rol);
