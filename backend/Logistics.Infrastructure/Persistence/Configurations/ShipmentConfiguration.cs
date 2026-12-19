using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logistics.Infrastructure.Persistence.Configurations;

public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    // 🔹 [Oscar Herrera] Define el mapeo Fluent API de Shipment hacia dbo.Envios usando la secuencia SeqNumeroRemesa (1000001+).
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Envios", "dbo");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.WaybillNumber)
            .HasColumnName("NumeroRemesa")
            .HasDefaultValueSql("NEXT VALUE FOR dbo.SeqNumeroRemesa")
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.HasIndex(e => e.WaybillNumber).IsUnique();
        builder.Property(e => e.CreatedAt).HasColumnName("FechaCreacion").IsRequired();

        builder.Property(e => e.SenderDocumentType).HasColumnName("RemitenteTipoDocumento").HasMaxLength(20).IsRequired();
        builder.Property(e => e.SenderDocumentNumber).HasColumnName("RemitenteNumeroDocumento").HasMaxLength(30).IsRequired();
        builder.Property(e => e.SenderFirstName).HasColumnName("RemitentePrimerNombre").HasMaxLength(60).IsRequired();
        builder.Property(e => e.SenderMiddleName).HasColumnName("RemitenteSegundoNombre").HasMaxLength(60);
        builder.Property(e => e.SenderLastName).HasColumnName("RemitentePrimerApellido").HasMaxLength(60).IsRequired();
        builder.Property(e => e.SenderSecondLastName).HasColumnName("RemitenteSegundoApellido").HasMaxLength(60);
        builder.Property(e => e.SenderCityCode).HasColumnName("RemitenteCiudadCodigo").HasMaxLength(10).IsRequired();
        builder.Property(e => e.SenderAddress).HasColumnName("RemitenteDireccion").HasMaxLength(200).IsRequired();
        builder.Property(e => e.SenderPhone).HasColumnName("RemitenteTelefono").HasMaxLength(20).IsRequired();

        builder.Property(e => e.RecipientDocumentType).HasColumnName("DestinatarioTipoDocumento").HasMaxLength(20).IsRequired();
        builder.Property(e => e.RecipientDocumentNumber).HasColumnName("DestinatarioNumeroDocumento").HasMaxLength(30).IsRequired();
        builder.Property(e => e.RecipientFirstName).HasColumnName("DestinatarioPrimerNombre").HasMaxLength(60).IsRequired();
        builder.Property(e => e.RecipientMiddleName).HasColumnName("DestinatarioSegundoNombre").HasMaxLength(60);
        builder.Property(e => e.RecipientLastName).HasColumnName("DestinatarioPrimerApellido").HasMaxLength(60).IsRequired();
        builder.Property(e => e.RecipientSecondLastName).HasColumnName("DestinatarioSegundoApellido").HasMaxLength(60);
        builder.Property(e => e.RecipientCityCode).HasColumnName("DestinatarioCiudadCodigo").HasMaxLength(10).IsRequired();
        builder.Property(e => e.RecipientAddress).HasColumnName("DestinatarioDireccion").HasMaxLength(200).IsRequired();
        builder.Property(e => e.RecipientPhone).HasColumnName("DestinatarioTelefono").HasMaxLength(20).IsRequired();

        builder.Property(e => e.LengthM).HasColumnName("LargoM").HasPrecision(10, 4).IsRequired();
        builder.Property(e => e.WidthM).HasColumnName("AnchoM").HasPrecision(10, 4).IsRequired();
        builder.Property(e => e.HeightM).HasColumnName("AltoM").HasPrecision(10, 4).IsRequired();
        builder.Property(e => e.VolumeM3).HasColumnName("VolumenM3").HasPrecision(10, 4).IsRequired();
        builder.Property(e => e.WeightKg).HasColumnName("PesoKg").HasPrecision(10, 2).IsRequired();
        builder.Property(e => e.DeclaredValue).HasColumnName("ValorDeclarado").HasPrecision(18, 2).IsRequired();

        builder.Property(e => e.GrossValue).HasColumnName("ValorBruto").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.AppliedSurchargePercentage).HasColumnName("PorcentajeRecargoAplicado").HasPrecision(5, 2).IsRequired();
        builder.Property(e => e.DeclaredValueCharge).HasColumnName("CargoValorDeclarado").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.Subtotal).HasColumnName("Subtotal").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.AppliedVatPercentage).HasColumnName("PorcentajeIvaAplicado").HasPrecision(5, 2).IsRequired();
        builder.Property(e => e.VatAmount).HasColumnName("ValorIva").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.TotalAmount).HasColumnName("TotalPagar").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.UserId).HasColumnName("UsuarioId");

        builder.HasOne(e => e.SenderCity)
            .WithMany()
            .HasForeignKey(e => e.SenderCityCode)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.RecipientCity)
            .WithMany()
            .HasForeignKey(e => e.RecipientCityCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
