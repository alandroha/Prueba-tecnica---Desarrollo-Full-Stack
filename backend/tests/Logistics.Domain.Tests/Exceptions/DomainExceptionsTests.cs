using Logistics.Domain.Enums;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Logistics.Domain.Tests.Services;
using Logistics.Domain.ValueObjects;
using Xunit;

namespace Logistics.Domain.Tests.Exceptions;

public sealed class DomainExceptionsTests
{
    private readonly LiquidationDomainService _sut = new();

    // 🔹 [Oscar Herrera] Escenario negativo obligatorio: valor declarado >= $1.500.001 debe lanzar BusinessRuleException.
    [Theory]
    [InlineData(1_500_001)]
    [InlineData(2_000_000)]
    public void Calculate_WhenDeclaredValueExceedsMax_ShouldThrowBusinessRuleException(decimal declaredValue)
    {
        var dimensions = new PackageDimensions(0.4m, 0.3m, 0.2m);

        var ex = Assert.Throws<BusinessRuleException>(() =>
            _sut.Calculate(
                dimensions,
                4m,
                declaredValue,
                LiquidationDomainServiceTests.DefaultParameters(),
                LiquidationDomainServiceTests.DefaultRanges()));

        Assert.Contains("tope máximo", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    // 🔹 [Oscar Herrera] Escenario negativo obligatorio: volumen >= 1.21 m³ (ej. 1.5 × 1.0 × 0.9 = 1.35 m³) debe lanzar BusinessRuleException.
    [Theory]
    [InlineData(1.5, 1.0, 0.9)]
    [InlineData(1.21, 1.0, 1.0)]
    public void Calculate_WhenVolumeExceedsMax_ShouldThrowBusinessRuleException(
        decimal lengthM,
        decimal widthM,
        decimal heightM)
    {
        var dimensions = new PackageDimensions(lengthM, widthM, heightM);

        var ex = Assert.Throws<BusinessRuleException>(() =>
            _sut.Calculate(
                dimensions,
                4m,
                80_000m,
                LiquidationDomainServiceTests.DefaultParameters(),
                LiquidationDomainServiceTests.DefaultRanges()));

        Assert.Contains("volumen", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, -0.5, 1)]
    [InlineData(1, 1, 0)]
    public void PackageDimensions_NonPositive_ShouldThrowArgumentException(decimal l, decimal w, decimal h)
    {
        Assert.Throws<ArgumentException>(() => new PackageDimensions(l, w, h));
    }

    [Theory]
    [InlineData("Juan1", "Pérez")]
    [InlineData("Juan", "Pérez@")]
    public void FullName_WithDigitsOrSymbols_ShouldThrowArgumentException(string firstName, string lastName)
    {
        Assert.Throws<ArgumentException>(() => new FullName(firstName, null, lastName, null));
    }

    [Theory]
    [InlineData(DocumentType.CC, "123A")]
    [InlineData(DocumentType.NIT, "900-1")]
    [InlineData(DocumentType.Pasaporte, "PA-99")]
    public void IdentityDocument_InvalidFormats_ShouldThrowArgumentException(DocumentType type, string number)
    {
        Assert.Throws<ArgumentException>(() => new IdentityDocument(type, number));
    }
}
