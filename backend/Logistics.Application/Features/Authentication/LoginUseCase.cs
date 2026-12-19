using Logistics.Application.DTOs.Auth;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.Features.Authentication;

public sealed class LoginUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
{
    // 🔹 [Oscar Herrera] Valida las credenciales del usuario contra la BD, verifica su estado activo y emite el JWT.
    public async Task<LoginResponse> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        var user = await userRepository.FindByUsernameAsync(username, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedDomainException("Credenciales inválidas o usuario inactivo.");
        }

        var tokenResult = tokenService.GenerateToken(user);

        return new LoginResponse(
            AccessToken: tokenResult.AccessToken,
            TokenType: "Bearer",
            ExpiresAtUtc: tokenResult.ExpiresAtUtc,
            Username: user.Username,
            NombreCompleto: user.FullName,
            Rol: user.Role);
    }
}
