using Logistics.Application.DTOs.Billing;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.Features.Billing;

public sealed class InvoiceDocumentUseCase(
    IShipmentRepository shipmentRepository,
    ICityRepository cityRepository)
{
    // 🔹 [Oscar Herrera] Genera la factura de venta emitida SIEMPRE a nombre del remitente con valor bruto, IVA y valor total.
    public async Task<InvoiceDocumentResponse> ExecuteAsync(
        long waybillNumber,
        CancellationToken cancellationToken = default)
    {
        var shipment = await shipmentRepository.FindByWaybillNumberAsync(waybillNumber, cancellationToken)
            ?? throw new NotFoundDomainException($"No existe un envío registrado con el número de remesa {waybillNumber}.");

        var cities = (await cityRepository.ListActiveAsync(cancellationToken))
            .ToDictionary(c => c.Code, c => c);

        cities.TryGetValue(shipment.SenderCityCode, out var originCity);
        cities.TryGetValue(shipment.RecipientCityCode, out var destinationCity);

        var senderFullName = string.Join(" ", new[]
        {
            shipment.SenderFirstName,
            shipment.SenderMiddleName,
            shipment.SenderLastName,
            shipment.SenderSecondLastName
        }.Where(part => !string.IsNullOrWhiteSpace(part)));

        return new InvoiceDocumentResponse(
            InvoiceNumber: $"FAC-{shipment.WaybillNumber}",
            WaybillNumber: shipment.WaybillNumber,
            IssuedAt: shipment.CreatedAt,
            BilledTo: new InvoiceBilledToDto(
                DocumentType: shipment.SenderDocumentType,
                DocumentNumber: shipment.SenderDocumentNumber,
                FullName: senderFullName,
                CityCode: shipment.SenderCityCode,
                CityName: originCity?.Name ?? shipment.SenderCityCode,
                Department: originCity?.Department ?? string.Empty,
                Address: shipment.SenderAddress,
                Phone: shipment.SenderPhone),
            OriginCityName: originCity?.Name ?? shipment.SenderCityCode,
            DestinationCityName: destinationCity?.Name ?? shipment.RecipientCityCode,
            GrossValue: shipment.GrossValue,
            AppliedSurchargePercentage: shipment.AppliedSurchargePercentage,
            DeclaredValueCharge: shipment.DeclaredValueCharge,
            Subtotal: shipment.Subtotal,
            AppliedVatPercentage: shipment.AppliedVatPercentage,
            VatAmount: shipment.VatAmount,
            TotalAmount: shipment.TotalAmount);
    }
}
