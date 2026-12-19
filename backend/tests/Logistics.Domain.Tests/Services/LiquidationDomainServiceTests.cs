using Logistics.Domain.Entities;
using Logistics.Domain.Services;
using Logistics.Domain.ValueObjects;
using Xunit;

namespace Logistics.Domain.Tests.Services;

public sealed class LiquidationDomainServiceTests
{
    private readonly LiquidationDomainService _sut = new();

    internal static LiquidationParameters DefaultParameters() => new(
        BaseRate: 45_000m,
        BaseWeightKg: 5m,
        AdditionalKgRate: 2_000m,
        MaxDeclaredValue: 1_500_000m,
        MaxVolumeM3: 1.2m,
        VatPercentage: 19m);

    internal static IReadOnlyList<DeclaredValueRange> DefaultRanges() =>
    [
        new DeclaredValueRange("R1", 1m, 100_000m, 1.0m),
        new DeclaredValueRange("R2", 100_001m, 500_000m, 1.5m),
        new DeclaredValueRange("R3", 500_001m, 750_000m, 2.5m),
        new DeclaredValueRange("R4", 750_001m, 1_000_000m, 3.0m),
        new DeclaredValueRange("R5", 1_000_001m, 1_500_000m, 4.0m),
    ];

    // 🔹 [Oscar Herrera] Valida los 3 escenarios exactos de liquidación definidos en la Sección 4 de la especificación técnica.
    [Theory]
    [InlineData(4, 0.4, 0.3, 0.2, 80_000, 0.024, 45_000.00, 1.0, 450.00, 45_450.00, 8_635.50, 54_085.50)]
    [InlineData(8, 0.5, 0.5, 0.4, 600_000, 0.100, 51_000.00, 2.5, 1_275.00, 52_275.00, 9_932.25, 62_207.25)]
    [InlineData(15, 1.0, 1.0, 1.0, 1_200_000, 1.000, 65_000.00, 4.0, 2_600.00, 67_600.00, 12_844.00, 80_444.00)]
    public void Calculate_OfficialScenarios_ShouldMatchExactValues(
        decimal weightKg,
        decimal lengthM,
        decimal widthM,
        decimal heightM,
        decimal declaredValue,
        decimal expectedVolumeM3,
        decimal expectedGrossValue,
        decimal expectedSurchargePct,
        decimal expectedDeclaredCharge,
        decimal expectedSubtotal,
        decimal expectedVatAmount,
        decimal expectedTotalAmount)
    {
        var dimensions = new PackageDimensions(lengthM, widthM, heightM);

        var result = _sut.Calculate(
            dimensions,
            weightKg,
            declaredValue,
            DefaultParameters(),
            DefaultRanges());

        Assert.Equal(expectedVolumeM3, result.VolumeM3);
        Assert.Equal(expectedGrossValue, result.GrossValue);
        Assert.Equal(expectedSurchargePct, result.AppliedSurchargePercentage);
        Assert.Equal(expectedDeclaredCharge, result.DeclaredValueCharge);
        Assert.Equal(expectedSubtotal, result.Subtotal);
        Assert.Equal(19m, result.AppliedVatPercentage);
        Assert.Equal(expectedVatAmount, result.VatAmount);
        Assert.Equal(expectedTotalAmount, result.TotalAmount);
    }

    // 🔹 [Oscar Herrera] Verifica que los cálculos respondan dinámicamente a cambios en parámetros sin valores quemados.
    [Fact]
    public void Calculate_WhenParametersChange_ShouldUseUpdatedParameters()
    {
        var dimensions = new PackageDimensions(0.5m, 0.5m, 0.4m);
        var customParameters = new LiquidationParameters(
            BaseRate: 60_000m,
            BaseWeightKg: 5m,
            AdditionalKgRate: 3_000m,
            MaxDeclaredValue: 1_500_000m,
            MaxVolumeM3: 1.2m,
            VatPercentage: 10m);

        var result = _sut.Calculate(dimensions, 5m, 80_000m, customParameters, DefaultRanges());

        Assert.Equal(60_000m, result.GrossValue);
        Assert.Equal(600m, result.DeclaredValueCharge);
        Assert.Equal(60_600m, result.Subtotal);
        Assert.Equal(6_060m, result.VatAmount);
        Assert.Equal(66_660m, result.TotalAmount);
    }
}
