using System.Security.Claims;
using Logistics.Application.DTOs.Shipments;
using Logistics.Application.Features.Shipments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ShipmentsController(
    CreateShipmentUseCase createShipmentUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Registra un envío validando estrictamente remitente, destinatario, paquete, volumen (<= 1.2 m³) y valor declarado (<= $1.500.000).
    [HttpPost]
    [EndpointSummary("Registrar y liquidar un nuevo envío")]
    [EndpointDescription("Valida las entradas en servidor, recalcula la tarifa y los impuestos en el Dominio con los parámetros vigentes de BD y genera el Número de Remesa consecutivo (1000001+).")]
    [ProducesResponseType(typeof(CreateShipmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CreateShipmentResponse>> Create(
        [FromBody] CreateShipmentRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid? userId = Guid.TryParse(userIdClaim, out var parsedId) ? parsedId : null;

        var response = await createShipmentUseCase.ExecuteAsync(request, userId, cancellationToken);
        return Created($"/api/shipments/{response.WaybillNumber}", response);
    }
}
