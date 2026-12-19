namespace Logistics.Domain.ValueObjects;

public sealed record ShipmentLiquidation(
    decimal VolumeM3,
    decimal GrossValue,
    decimal AppliedSurchargePercentage,
    decimal DeclaredValueCharge,
    decimal Subtotal,
    decimal AppliedVatPercentage,
    decimal VatAmount,
    decimal TotalAmount);
