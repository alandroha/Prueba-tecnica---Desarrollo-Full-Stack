using Logistics.Application.DTOs.Parameters;
using Logistics.Application.Features.Parameters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/parameters")]
[Authorize]
public sealed class ParametersController(ParametersUseCase parametersUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Retorna los límites (volumen máximo, tope valor declarado) y parámetros tarifarios vigentes desde la BD.
    [HttpGet]
    [EndpointSummary("Consultar parámetros y límites de envío")]
    [EndpointDescription("Obtiene en vivo desde la base de datos el límite volumétrico (m³), tope de valor declarado, tarifas, IVA y rangos de recargo.")]
    [ProducesResponseType(typeof(LiquidationParametersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LiquidationParametersResponse>> List(CancellationToken cancellationToken)
    {
        var response = await parametersUseCase.ExecuteAsync(cancellationToken);
        return Ok(response);
    }
}
