using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces.Services;

public sealed record TokenResult(string AccessToken, DateTime ExpiresAtUtc);

public interface ITokenService
{
    // 🔹 [Oscar Herrera] Genera y firma un token JWT con los claims del usuario y su fecha de expiración.
    TokenResult GenerateToken(User user);
}
