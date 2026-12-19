using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

public sealed class CityRepository(LogisticsDbContext context) : ICityRepository
{
    // 🔹 [Oscar Herrera] Consulta las ciudades capitales activas ordenadas por nombre.
    public async Task<IReadOnlyList<City>> ListActiveAsync(CancellationToken cancellationToken = default)
    {
        return await context.Cities
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    // 🔹 [Oscar Herrera] Valida en base de datos si el código de ciudad existe y está activo.
    public async Task<bool> ExistsActiveAsync(string code, CancellationToken cancellationToken = default)
    {
        return await context.Cities
            .AsNoTracking()
            .AnyAsync(c => c.Code == code && c.IsActive, cancellationToken);
    }
}
