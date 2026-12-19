using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(LogisticsDbContext context) : IUserRepository
{
    // 🔹 [Oscar Herrera] Busca un usuario por Username usando AsNoTracking para consultas de solo lectura.
    public async Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }
}
