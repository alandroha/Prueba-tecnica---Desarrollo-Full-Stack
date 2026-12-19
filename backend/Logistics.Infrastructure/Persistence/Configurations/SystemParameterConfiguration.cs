using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class SystemParameterConfiguration : IEntityTypeConfiguration<SystemParameter>
{
    // 🔹 [Oscar Herrera] Define el mapeo Fluent API de la entidad SystemParameter hacia la tabla dbo.ParametrosSistema.
    public void Configure(EntityTypeBuilder<SystemParameter> builder)
    {
        builder.ToTable("ParametrosSistema", "dbo");
        builder.HasKey(p => p.Key);

        builder.Property(p => p.Key).HasColumnName("Clave").HasMaxLength(100).IsRequired();
        builder.Property(p => p.DecimalValue).HasColumnName("ValorDecimal").HasPrecision(18, 4).IsRequired();
        builder.Property(p => p.Description).HasColumnName("Descripcion").HasMaxLength(255).IsRequired();
        builder.Property(p => p.Unit).HasColumnName("Unidad").HasMaxLength(30);
        builder.Property(p => p.UpdatedAt).HasColumnName("FechaActualizacion").IsRequired();
    }
}
