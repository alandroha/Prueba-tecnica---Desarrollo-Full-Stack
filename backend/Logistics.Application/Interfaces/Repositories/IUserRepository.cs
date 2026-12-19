using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces.Repositories;

public interface IUserRepository
{
    // 🔹 [Oscar Herrera] Consulta un usuario por su nombre de usuario de forma asíncrona sin seguimiento de cambios.
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
