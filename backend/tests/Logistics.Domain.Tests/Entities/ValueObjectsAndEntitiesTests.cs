using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Logistics.Domain.ValueObjects;
using Xunit;

namespace Logistics.Domain.Tests.Entities;

public sealed class ValueObjectsAndEntitiesTests
{
    [Fact]
    public void PackageDimensions_ValidValues_ShouldCalculateVolumeRoundedTo4Decimals()
    {
        var dimensions = new PackageDimensions(0.4m, 0.3m, 0.2m);

        Assert.Equal(0.024m, dimensions.VolumeM3);
    }

    [Fact]
    public void FullName_ValidSpanishLetters_ShouldFormatWithoutExtraSpaces()
    {
        var fullName = new FullName("José", null, "Peña", "Álvarez");

        Assert.Equal("José Peña Álvarez", fullName.ToString());
    }

    [Theory]
    [InlineData(DocumentType.CC, "10203040")]
    [InlineData(DocumentType.NIT, "900123456")]
    [InlineData(DocumentType.CE, "AB123456")]
    [InlineData(DocumentType.Pasaporte, "pa998877")]
    public void IdentityDocument_ValidFormats_ShouldNormalizeUpperCase(DocumentType type, string number)
    {
        var doc = new IdentityDocument(type, number);

        Assert.Equal(type, doc.Type);
        Assert.Equal(number.Trim().ToUpperInvariant(), doc.Number);
    }

    [Fact]
    public void DeclaredValueRange_AppliesTo_ShouldRespectMinMaxAndActiveFlag()
    {
        var activeRange = new DeclaredValueRange("R1", 1m, 100_000m, 1.0m, isActive: true);
        var inactiveRange = new DeclaredValueRange("R2", 1m, 100_000m, 1.0m, isActive: false);

        Assert.True(activeRange.AppliesTo(80_000m));
        Assert.False(activeRange.AppliesTo(100_001m));
        Assert.False(inactiveRange.AppliesTo(80_000m));
    }
}
