using Logistics.Application.DTOs.Shipments;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.Services;
using Logistics.Domain.ValueObjects;

namespace Logistics.Application.Features.Shipments;

public sealed class CreateShipmentUseCase(
    CreateShipmentRequestValidator validator,
    ICityRepository cityRepository,
    IParameterRepository parameterRepository,
    IShipmentRepository shipmentRepository,
    LiquidationDomainService liquidationDomainService)
{
    // 🔹 [Oscar Herrera] Valida entradas, verifica ciudades, recalcula la liquidación en Dominio contra parámetros de BD y registra el envío con su número de remesa.
    public async Task<CreateShipmentResponse> ExecuteAsync(
        CreateShipmentRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        validator.Validate(request);

        var originExists = await cityRepository.ExistsActiveAsync(request.Sender.CityCode.Trim(), cancellationToken);
        if (!originExists)
            throw new ArgumentException($"La ciudad de origen '{request.Sender.CityCode}' no existe o no está activa.");

        var destinationExists = await cityRepository.ExistsActiveAsync(request.Recipient.CityCode.Trim(), cancellationToken);
        if (!destinationExists)
            throw new ArgumentException($"La ciudad de destino '{request.Recipient.CityCode}' no existe o no está activa.");

        var parameters = await parameterRepository.LoadLiquidationParametersAsync(cancellationToken);
        var ranges = await parameterRepository.ListActiveDeclaredValueRangesAsync(cancellationToken);

        var dimensions = new PackageDimensions(
            request.Package.LengthM,
            request.Package.WidthM,
            request.Package.HeightM);

        var liquidation = liquidationDomainService.Calculate(
            dimensions,
            request.Package.WeightKg,
            request.Package.DeclaredValue,
            parameters,
            ranges);

        var senderDoc = new IdentityDocument(
            Enum.Parse<DocumentType>(request.Sender.DocumentType.Trim(), ignoreCase: true),
            request.Sender.DocumentNumber);

        var senderName = new FullName(
            request.Sender.FirstName,
            request.Sender.MiddleName,
            request.Sender.LastName,
            request.Sender.SecondLastName);

        var recipientDoc = new IdentityDocument(
            Enum.Parse<DocumentType>(request.Recipient.DocumentType.Trim(), ignoreCase: true),
            request.Recipient.DocumentNumber);

        var recipientName = new FullName(
            request.Recipient.FirstName,
            request.Recipient.MiddleName,
            request.Recipient.LastName,
            request.Recipient.SecondLastName);

        var shipment = new Shipment(
            senderDoc,
            senderName,
            request.Sender.CityCode,
            request.Sender.Address,
            request.Sender.Phone,
            recipientDoc,
            recipientName,
            request.Recipient.CityCode,
            request.Recipient.Address,
            request.Recipient.Phone,
            dimensions,
            request.Package.WeightKg,
            request.Package.DeclaredValue,
            liquidation,
            userId);

        var saved = await shipmentRepository.AddAsync(shipment, cancellationToken);

        return new CreateShipmentResponse(
            Id: saved.Id,
            WaybillNumber: saved.WaybillNumber,
            CreatedAt: saved.CreatedAt,
            Sender: new ParticipantResponse(
                saved.SenderDocumentType,
                saved.SenderDocumentNumber,
                saved.SenderFirstName,
                saved.SenderMiddleName,
                saved.SenderLastName,
                saved.SenderSecondLastName,
                saved.SenderCityCode,
                saved.SenderAddress,
                saved.SenderPhone),
            Recipient: new ParticipantResponse(
                saved.RecipientDocumentType,
                saved.RecipientDocumentNumber,
                saved.RecipientFirstName,
                saved.RecipientMiddleName,
                saved.RecipientLastName,
                saved.RecipientSecondLastName,
                saved.RecipientCityCode,
                saved.RecipientAddress,
                saved.RecipientPhone),
            LengthM: saved.LengthM,
            WidthM: saved.WidthM,
            HeightM: saved.HeightM,
            VolumeM3: saved.VolumeM3,
            WeightKg: saved.WeightKg,
            DeclaredValue: saved.DeclaredValue,
            GrossValue: saved.GrossValue,
            AppliedSurchargePercentage: saved.AppliedSurchargePercentage,
            DeclaredValueCharge: saved.DeclaredValueCharge,
            Subtotal: saved.Subtotal,
            AppliedVatPercentage: saved.AppliedVatPercentage,
            VatAmount: saved.VatAmount,
            TotalAmount: saved.TotalAmount);
    }
}
