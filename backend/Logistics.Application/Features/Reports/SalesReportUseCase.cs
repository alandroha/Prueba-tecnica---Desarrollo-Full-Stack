using Logistics.Application.DTOs.Reports;
using Logistics.Application.Interfaces.Repositories;

namespace Logistics.Application.Features.Reports;

public sealed class SalesReportUseCase(IShipmentRepository shipmentRepository)
{
    // 🔹 [Oscar Herrera] Consulta las ventas registradas en una sola operación usando las ciudades cargadas por Include.
    public async Task<IReadOnlyList<SalesReportItemDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var shipments = await shipmentRepository.ListAllOrderedAsync(cancellationToken);

        return shipments.Select(shipment => new SalesReportItemDto(
            WaybillNumber: shipment.WaybillNumber,
            CreatedAt: shipment.CreatedAt,
            SenderCityCode: shipment.SenderCityCode,
            SenderCityName: shipment.SenderCity?.Name ?? shipment.SenderCityCode,
            SenderDepartment: shipment.SenderCity?.Department ?? string.Empty,
            SenderAddress: shipment.SenderAddress,
            RecipientCityCode: shipment.RecipientCityCode,
            RecipientCityName: shipment.RecipientCity?.Name ?? shipment.RecipientCityCode,
            RecipientDepartment: shipment.RecipientCity?.Department ?? string.Empty,
            RecipientAddress: shipment.RecipientAddress,
            WeightKg: shipment.WeightKg,
            DeclaredValue: shipment.DeclaredValue,
            TotalAmount: shipment.TotalAmount)).ToList();
    }
}
