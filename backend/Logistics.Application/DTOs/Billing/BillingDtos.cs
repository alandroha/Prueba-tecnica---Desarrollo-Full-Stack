namespace Logistics.Application.DTOs.Billing;

public sealed record WaybillParticipantDto(
    string DocumentType,
    string DocumentNumber,
    string FullName,
    string CityCode,
    string CityName,
    string Department,
    string Address,
    string Phone);

public sealed record WaybillDocumentResponse(
    long WaybillNumber,
    DateTime CreatedAt,
    WaybillParticipantDto Sender,
    WaybillParticipantDto Recipient,
    decimal WeightKg,
    decimal LengthM,
    decimal WidthM,
    decimal HeightM,
    decimal VolumeM3,
    decimal DeclaredValue);

public sealed record InvoiceBilledToDto(
    string DocumentType,
    string DocumentNumber,
    string FullName,
    string CityCode,
    string CityName,
    string Department,
    string Address,
    string Phone);

public sealed record InvoiceDocumentResponse(
    string InvoiceNumber,
    long WaybillNumber,
    DateTime IssuedAt,
    InvoiceBilledToDto BilledTo,
    string OriginCityName,
    string DestinationCityName,
    decimal GrossValue,
    decimal AppliedSurchargePercentage,
    decimal DeclaredValueCharge,
    decimal Subtotal,
    decimal AppliedVatPercentage,
    decimal VatAmount,
    decimal TotalAmount);
