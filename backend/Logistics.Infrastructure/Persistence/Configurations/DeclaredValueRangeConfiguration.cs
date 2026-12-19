using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class DeclaredValueRangeConfiguration : IEntityTypeConfiguration<DeclaredValueRange>
{
    // 🔹 [Oscar Herrera] Define el mapeo Fluent API de la entidad DeclaredValueRange hacia la tabla dbo.RangosValorDeclarado.
    public void Configure(EntityTypeBuilder<DeclaredValueRange> builder)
    {
        builder.ToTable("RangosValorDeclarado", "dbo");
        builder.HasKey(r => r.Code);

        builder.Property(r => r.Code).HasColumnName("Codigo").HasMaxLength(50).IsRequired();
        builder.Property(r => r.MinValue).HasColumnName("ValorMinimo").HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.MaxValue).HasColumnName("ValorMaximo").HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.SurchargePercentage).HasColumnName("PorcentajeRecargo").HasPrecision(5, 2).IsRequired();
        builder.Property(r => r.IsActive).HasColumnName("Activo").IsRequired();
    }
}
