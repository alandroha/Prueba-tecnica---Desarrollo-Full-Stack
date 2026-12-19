using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    // 🔹 [Oscar Herrera] Define el mapeo Fluent API de la entidad User hacia la tabla dbo.Usuarios.
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Usuarios", "dbo");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Username).HasColumnName("Username").HasMaxLength(100).IsRequired();
        builder.HasIndex(u => u.Username).IsUnique();

        builder.Property(u => u.FullName).HasColumnName("NombreCompleto").HasMaxLength(150).IsRequired();
        builder.Property(u => u.Role).HasColumnName("Rol").HasMaxLength(50).IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("PasswordHash").HasMaxLength(255).IsRequired();
        builder.Property(u => u.IsActive).HasColumnName("Activo").IsRequired();
        builder.Property(u => u.CreatedAt).HasColumnName("FechaCreacion").IsRequired();
    }
}
