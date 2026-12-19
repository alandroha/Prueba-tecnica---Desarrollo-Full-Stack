using Logistics.Application.DTOs.Billing;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Exceptions;

namespace Logistics.Application.Features.Billing;

public sealed class WaybillDocumentUseCase(
    IShipmentRepository shipmentRepository,
    ICityRepository cityRepository)
{
    // 🔹 [Oscar Herrera] Construye el soporte de Remesa (Guía) con los datos completos de remitente, destinatario, ciudades y paquete.
    public async Task<WaybillDocumentResponse> ExecuteAsync(
        long waybillNumber,
        CancellationToken cancellationToken = default)
    {
        var shipment = await shipmentRepository.FindByWaybillNumberAsync(waybillNumber, cancellationToken)
            ?? throw new NotFoundDomainException($"No existe un envío registrado con el número de remesa {waybillNumber}.");

        var cities = (await cityRepository.ListActiveAsync(cancellationToken))
            .ToDictionary(c => c.Code, c => c);

        cities.TryGetValue(shipment.SenderCityCode, out var senderCity);
        cities.TryGetValue(shipment.RecipientCityCode, out var recipientCity);

        var senderFullName = JoinFullName(
            shipment.SenderFirstName,
            shipment.SenderMiddleName,
            shipment.SenderLastName,
            shipment.SenderSecondLastName);

        var recipientFullName = JoinFullName(
            shipment.RecipientFirstName,
            shipment.RecipientMiddleName,
            shipment.RecipientLastName,
            shipment.RecipientSecondLastName);

        return new WaybillDocumentResponse(
            WaybillNumber: shipment.WaybillNumber,
            CreatedAt: shipment.CreatedAt,
            Sender: new WaybillParticipantDto(
                DocumentType: shipment.SenderDocumentType,
                DocumentNumber: shipment.SenderDocumentNumber,
                FullName: senderFullName,
                CityCode: shipment.SenderCityCode,
                CityName: senderCity?.Name ?? shipment.SenderCityCode,
                Department: senderCity?.Department ?? string.Empty,
                Address: shipment.SenderAddress,
                Phone: shipment.SenderPhone),
            Recipient: new WaybillParticipantDto(
                DocumentType: shipment.RecipientDocumentType,
                DocumentNumber: shipment.RecipientDocumentNumber,
                FullName: recipientFullName,
                CityCode: shipment.RecipientCityCode,
                CityName: recipientCity?.Name ?? shipment.RecipientCityCode,
                Department: recipientCity?.Department ?? string.Empty,
                Address: shipment.RecipientAddress,
                Phone: shipment.RecipientPhone),
            WeightKg: shipment.WeightKg,
            LengthM: shipment.LengthM,
            WidthM: shipment.WidthM,
            HeightM: shipment.HeightM,
            VolumeM3: shipment.VolumeM3,
            DeclaredValue: shipment.DeclaredValue);
    }

    // 🔹 [Oscar Herrera] Une las 4 casillas de nombre y apellido omitiendo valores vacíos u opcionales nulos.
    private static string JoinFullName(
        string firstName,
        string? middleName,
        string lastName,
        string? secondLastName)
    {
        return string.Join(" ", new[] { firstName, middleName, lastName, secondLastName }
            .Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}
