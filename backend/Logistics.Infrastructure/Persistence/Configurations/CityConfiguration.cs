using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    // 🔹 [Oscar Herrera] Define el mapeo Fluent API de la entidad City hacia la tabla dbo.Ciudades.
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Ciudades", "dbo");
        builder.HasKey(c => c.Code);

        builder.Property(c => c.Code).HasColumnName("Codigo").HasMaxLength(10).IsRequired();
        builder.Property(c => c.Name).HasColumnName("Nombre").HasMaxLength(100).IsRequired();
        builder.Property(c => c.Department).HasColumnName("Departamento").HasMaxLength(100).IsRequired();
        builder.Property(c => c.IsActive).HasColumnName("Activo").IsRequired();
    }
}
