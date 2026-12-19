using Logistics.Application.DTOs.Reports;
using Logistics.Application.Features.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public sealed class ReportsController(SalesReportUseCase salesReportUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Retorna el listado tabular de todas las ventas registradas para auditoría y reimpresión de documentos.
    [HttpGet("sales")]
    [EndpointSummary("Consultar reporte de ventas")]
    [EndpointDescription("Retorna todas las ventas registradas ordenadas de la más reciente a la más antigua con número de remesa, origen, destino, peso, valor declarado y total.")]
    [ProducesResponseType(typeof(IReadOnlyList<SalesReportItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<SalesReportItemDto>>> Sales(CancellationToken cancellationToken)
    {
        var items = await salesReportUseCase.ExecuteAsync(cancellationToken);
        return Ok(items);
    }
}
