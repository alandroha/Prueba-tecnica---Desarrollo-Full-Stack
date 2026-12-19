namespace Logistics.Application.DTOs.Parameters;

public sealed record DeclaredValueRangeResponse(
    string Code,
    decimal MinValue,
    decimal MaxValue,
    decimal SurchargePercentage);

public sealed record LiquidationParametersResponse(
    decimal BaseRate,
    decimal BaseWeightKg,
    decimal AdditionalKgRate,
    decimal MaxDeclaredValue,
    decimal MaxVolumeM3,
    decimal VatPercentage,
    IReadOnlyList<DeclaredValueRangeResponse> DeclaredValueRanges);
