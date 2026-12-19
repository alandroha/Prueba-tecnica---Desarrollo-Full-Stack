using Logistics.Application.DTOs.Billing;
using Logistics.Application.Features.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers;

[ApiController]
[Route("api/billing")]
[Authorize]
public sealed class BillingController(
    WaybillDocumentUseCase waybillDocumentUseCase,
    InvoiceDocumentUseCase invoiceDocumentUseCase) : ControllerBase
{
    // 🔹 [Oscar Herrera] Retorna los datos completos de la Remesa (Guía) para su visualización e impresión.
    [HttpGet("{waybillNumber:long}/waybill")]
    [EndpointSummary("Obtener soporte de Remesa (Guía)")]
    [EndpointDescription("Retorna todos los datos completos del envío (número de remesa, remitente, destinatario, ciudades de origen/destino, peso, volumen y valor declarado) para imprimir la guía.")]
    [ProducesResponseType(typeof(WaybillDocumentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WaybillDocumentResponse>> Waybill(
        long waybillNumber,
        CancellationToken cancellationToken)
    {
        var response = await waybillDocumentUseCase.ExecuteAsync(waybillNumber, cancellationToken);
        return Ok(response);
    }

    // 🔹 [Oscar Herrera] Retorna la factura de venta emitida SIEMPRE a nombre del remitente con valor bruto, IVA y total.
    [HttpGet("{waybillNumber:long}/invoice")]
    [EndpointSummary("Generar Factura de Venta (a nombre del remitente)")]
    [EndpointDescription("Retorna la factura de venta emitida siempre a nombre del remitente, incluyendo sus datos completos, valor bruto, recargo, IVA y total a pagar.")]
    [ProducesResponseType(typeof(InvoiceDocumentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceDocumentResponse>> Invoice(
        long waybillNumber,
        CancellationToken cancellationToken)
    {
        var response = await invoiceDocumentUseCase.ExecuteAsync(waybillNumber, cancellationToken);
        return Ok(response);
    }
}
