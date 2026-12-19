using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces.Repositories;

public interface ICityRepository
{
    // 🔹 [Oscar Herrera] Lista el catálogo de ciudades capitales activas ordenadas alfabéticamente.
    Task<IReadOnlyList<City>> ListActiveAsync(CancellationToken cancellationToken = default);

    // 🔹 [Oscar Herrera] Verifica si existe una ciudad activa con el código DANE especificado.
    Task<bool> ExistsActiveAsync(string code, CancellationToken cancellationToken = default);
}
