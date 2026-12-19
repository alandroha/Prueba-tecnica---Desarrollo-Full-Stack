using Logistics.Application.DTOs.Cities;
using Logistics.Application.Interfaces.Repositories;

namespace Logistics.Application.Features.Cities;

public sealed class CitiesUseCase(ICityRepository cityRepository)
{
    // 🔹 [Oscar Herrera] Consulta y mapea el catálogo de ciudades capitales activas para listas desplegables de origen y destino.
    public async Task<IReadOnlyList<CityResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var cities = await cityRepository.ListActiveAsync(cancellationToken);
        return cities
            .Select(c => new CityResponse(c.Code, c.Name, c.Department))
            .ToList();
    }
}
