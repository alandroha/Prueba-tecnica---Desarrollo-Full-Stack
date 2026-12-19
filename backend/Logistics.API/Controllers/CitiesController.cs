using Logistics.Application.DTOs.Cities;
using Logistics.Application.Features.Cities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/cities")]
[Authorize]
public sealed class CitiesController(CitiesUseCase citiesUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Retorna el catálogo de ciudades capitales de Colombia activas desde la base de datos.
    [HttpGet]
    [EndpointSummary("Listar ciudades capitales de Colombia")]
    [EndpointDescription("Obtiene el catálogo de ciudades activas desde la base de datos para las listas desplegables de origen y destino.")]
    [ProducesResponseType(typeof(IReadOnlyList<CityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CityResponse>>> List(CancellationToken cancellationToken)
    {
        var cities = await citiesUseCase.ExecuteAsync(cancellationToken);
        return Ok(cities);
    }
}
