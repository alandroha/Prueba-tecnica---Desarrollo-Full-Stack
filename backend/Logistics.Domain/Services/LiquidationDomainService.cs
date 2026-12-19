using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Services;

public sealed record LiquidationParameters(
    decimal BaseRate,
    decimal BaseWeightKg,
    decimal AdditionalKgRate,
    decimal MaxDeclaredValue,
    decimal MaxVolumeM3,
    decimal VatPercentage);

public sealed class LiquidationDomainService
{
    // 🔹 [Oscar Herrera] Calcula la liquidación completa del envío aplicando límites volumétricos, tope de valor declarado, peso, recargo e IVA parametrizados.
    public ShipmentLiquidation Calculate(
        PackageDimensions dimensions,
        decimal weightKg,
        decimal declaredValue,
        LiquidationParameters parameters,
        IReadOnlyCollection<DeclaredValueRange> ranges)
    {
        if (weightKg <= 0)
            throw new BusinessRuleException("El peso del paquete debe ser mayor a 0 kg.");

        if (declaredValue <= 0)
            throw new BusinessRuleException("El valor declarado debe ser mayor a $0.");

        if (dimensions.VolumeM3 > parameters.MaxVolumeM3)
        {
            throw new BusinessRuleException(
                $"El volumen calculado ({dimensions.VolumeM3:0.###} m³) excede el límite máximo permitido de {parameters.MaxVolumeM3:0.##} m³.");
        }

        if (declaredValue > parameters.MaxDeclaredValue)
        {
            throw new BusinessRuleException(
                $"El valor declarado (${declaredValue:N0}) supera el tope máximo permitido de ${parameters.MaxDeclaredValue:N0}.");
        }

        var grossValue = weightKg <= parameters.BaseWeightKg
            ? parameters.BaseRate
            : parameters.BaseRate + ((weightKg - parameters.BaseWeightKg) * parameters.AdditionalKgRate);

        var applicableRange = ranges.FirstOrDefault(r => r.AppliesTo(declaredValue))
            ?? throw new BusinessRuleException(
                $"No existe un rango de recargo parametrizado para el valor declarado (${declaredValue:N0}).");

        var declaredValueCharge = Math.Round(
            grossValue * (applicableRange.SurchargePercentage / 100m),
            2,
            MidpointRounding.AwayFromZero);

        var subtotal = grossValue + declaredValueCharge;
        var vatAmount = Math.Round(
            subtotal * (parameters.VatPercentage / 100m),
            2,
            MidpointRounding.AwayFromZero);

        var totalAmount = subtotal + vatAmount;

        return new ShipmentLiquidation(
            VolumeM3: dimensions.VolumeM3,
            GrossValue: Math.Round(grossValue, 2, MidpointRounding.AwayFromZero),
            AppliedSurchargePercentage: applicableRange.SurchargePercentage,
            DeclaredValueCharge: declaredValueCharge,
            Subtotal: Math.Round(subtotal, 2, MidpointRounding.AwayFromZero),
            AppliedVatPercentage: parameters.VatPercentage,
            VatAmount: vatAmount,
            TotalAmount: Math.Round(totalAmount, 2, MidpointRounding.AwayFromZero));
    }
}
