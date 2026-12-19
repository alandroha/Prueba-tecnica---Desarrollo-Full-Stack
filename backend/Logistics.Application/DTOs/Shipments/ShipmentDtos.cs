using System.ComponentModel.DataAnnotations;

namespace Logistics.Application.DTOs.Shipments;

public sealed record ParticipantRequest
{
    [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
    public string DocumentType { get; init; } = string.Empty;

    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    public string DocumentNumber { get; init; } = string.Empty;

    [Required(ErrorMessage = "El primer nombre es obligatorio.")]
    public string FirstName { get; init; } = string.Empty;

    public string? MiddleName { get; init; }

    [Required(ErrorMessage = "El primer apellido es obligatorio.")]
    public string LastName { get; init; } = string.Empty;

    public string? SecondLastName { get; init; }

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    public string CityCode { get; init; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    public string Address { get; init; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    public string Phone { get; init; } = string.Empty;
}

public sealed record PackageRequest
{
    [Range(0.0001, 999999, ErrorMessage = "El largo debe ser mayor a 0.")]
    public decimal LengthM { get; init; }

    [Range(0.0001, 999999, ErrorMessage = "El ancho debe ser mayor a 0.")]
    public decimal WidthM { get; init; }

    [Range(0.0001, 999999, ErrorMessage = "El alto debe ser mayor a 0.")]
    public decimal HeightM { get; init; }

    [Range(0.01, 999999, ErrorMessage = "El peso debe ser mayor a 0.")]
    public decimal WeightKg { get; init; }

    [Range(1, 999999999, ErrorMessage = "El valor declarado debe ser mayor a 0.")]
    public decimal DeclaredValue { get; init; }
}

public sealed record CreateShipmentRequest
{
    [Required(ErrorMessage = "Los datos del remitente son obligatorios.")]
    public ParticipantRequest Sender { get; init; } = new();

    [Required(ErrorMessage = "Los datos del destinatario son obligatorios.")]
    public ParticipantRequest Recipient { get; init; } = new();

    [Required(ErrorMessage = "Los datos del paquete son obligatorios.")]
    public PackageRequest Package { get; init; } = new();
}

public sealed record ParticipantResponse(
    string DocumentType,
    string DocumentNumber,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string CityCode,
    string Address,
    string Phone);

public sealed record CreateShipmentResponse(
    Guid Id,
    long WaybillNumber,
    DateTime CreatedAt,
    ParticipantResponse Sender,
    ParticipantResponse Recipient,
    decimal LengthM,
    decimal WidthM,
    decimal HeightM,
    decimal VolumeM3,
    decimal WeightKg,
    decimal DeclaredValue,
    decimal GrossValue,
    decimal AppliedSurchargePercentage,
    decimal DeclaredValueCharge,
    decimal Subtotal,
    decimal AppliedVatPercentage,
    decimal VatAmount,
    decimal TotalAmount);
