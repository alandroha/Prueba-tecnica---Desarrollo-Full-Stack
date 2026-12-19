using Logistics.Domain.ValueObjects;

namespace Logistics.Domain.Entities;

public sealed class Shipment
{
    public Guid Id { get; private set; }
    public long WaybillNumber { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public string SenderDocumentType { get; private set; } = string.Empty;
    public string SenderDocumentNumber { get; private set; } = string.Empty;
    public string SenderFirstName { get; private set; } = string.Empty;
    public string? SenderMiddleName { get; private set; }
    public string SenderLastName { get; private set; } = string.Empty;
    public string? SenderSecondLastName { get; private set; }
    public string SenderCityCode { get; private set; } = string.Empty;
    public string SenderAddress { get; private set; } = string.Empty;
    public string SenderPhone { get; private set; } = string.Empty;

    public string RecipientDocumentType { get; private set; } = string.Empty;
    public string RecipientDocumentNumber { get; private set; } = string.Empty;
    public string RecipientFirstName { get; private set; } = string.Empty;
    public string? RecipientMiddleName { get; private set; }
    public string RecipientLastName { get; private set; } = string.Empty;
    public string? RecipientSecondLastName { get; private set; }
    public string RecipientCityCode { get; private set; } = string.Empty;
    public string RecipientAddress { get; private set; } = string.Empty;
    public string RecipientPhone { get; private set; } = string.Empty;

    public decimal LengthM { get; private set; }
    public decimal WidthM { get; private set; }
    public decimal HeightM { get; private set; }
    public decimal VolumeM3 { get; private set; }
    public decimal WeightKg { get; private set; }
    public decimal DeclaredValue { get; private set; }

    public decimal GrossValue { get; private set; }
    public decimal AppliedSurchargePercentage { get; private set; }
    public decimal DeclaredValueCharge { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal AppliedVatPercentage { get; private set; }
    public decimal VatAmount { get; private set; }
    public decimal TotalAmount { get; private set; }

    public Guid? UserId { get; private set; }

    public City? SenderCity { get; private set; }
    public City? RecipientCity { get; private set; }

    private Shipment() { }

    // 🔹 [Oscar Herrera] Construye una entidad Shipment válida con remitente, destinatario, dimensiones y liquidación calculada por el Dominio.
    public Shipment(
        IdentityDocument senderDocument,
        FullName senderName,
        string senderCityCode,
        string senderAddress,
        string senderPhone,
        IdentityDocument recipientDocument,
        FullName recipientName,
        string recipientCityCode,
        string recipientAddress,
        string recipientPhone,
        PackageDimensions dimensions,
        decimal weightKg,
        decimal declaredValue,
        ShipmentLiquidation liquidation,
        Guid? userId = null)
    {
        if (weightKg <= 0)
            throw new ArgumentException("El peso del paquete debe ser mayor a 0.", nameof(weightKg));
        if (declaredValue <= 0)
            throw new ArgumentException("El valor declarado debe ser mayor a 0.", nameof(declaredValue));

        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;

        SenderDocumentType = senderDocument.Type.ToString();
        SenderDocumentNumber = senderDocument.Number;
        SenderFirstName = senderName.FirstName;
        SenderMiddleName = senderName.MiddleName;
        SenderLastName = senderName.LastName;
        SenderSecondLastName = senderName.SecondLastName;
        SenderCityCode = senderCityCode.Trim();
        SenderAddress = senderAddress.Trim();
        SenderPhone = senderPhone.Trim();

        RecipientDocumentType = recipientDocument.Type.ToString();
        RecipientDocumentNumber = recipientDocument.Number;
        RecipientFirstName = recipientName.FirstName;
        RecipientMiddleName = recipientName.MiddleName;
        RecipientLastName = recipientName.LastName;
        RecipientSecondLastName = recipientName.SecondLastName;
        RecipientCityCode = recipientCityCode.Trim();
        RecipientAddress = recipientAddress.Trim();
        RecipientPhone = recipientPhone.Trim();

        LengthM = dimensions.LengthM;
        WidthM = dimensions.WidthM;
        HeightM = dimensions.HeightM;
        VolumeM3 = liquidation.VolumeM3;
        WeightKg = weightKg;
        DeclaredValue = declaredValue;

        GrossValue = liquidation.GrossValue;
        AppliedSurchargePercentage = liquidation.AppliedSurchargePercentage;
        DeclaredValueCharge = liquidation.DeclaredValueCharge;
        Subtotal = liquidation.Subtotal;
        AppliedVatPercentage = liquidation.AppliedVatPercentage;
        VatAmount = liquidation.VatAmount;
        TotalAmount = liquidation.TotalAmount;
        UserId = userId;
    }
}
