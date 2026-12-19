using System.Text.RegularExpressions;
using Logistics.Domain.Enums;

namespace Logistics.Domain.ValueObjects;

public sealed partial record IdentityDocument
{
    public DocumentType Type { get; }
    public string Number { get; }

    // 🔹 [Oscar Herrera] Construye un documento de identidad validando el formato permitido según su tipo (CC, CE, NIT o Pasaporte).
    public IdentityDocument(DocumentType type, string number)
    {
        if (!Enum.IsDefined(type))
            throw new ArgumentException("El tipo de documento no es válido.", nameof(type));

        if (string.IsNullOrWhiteSpace(number))
            throw new ArgumentException("El número de documento es obligatorio.", nameof(number));

        var trimmed = number.Trim();

        var isValid = type switch
        {
            DocumentType.CC or DocumentType.NIT => NumericOnlyRegex().IsMatch(trimmed),
            DocumentType.CE or DocumentType.Pasaporte => AlphanumericRegex().IsMatch(trimmed),
            _ => false
        };

        if (!isValid)
        {
            throw new ArgumentException(
                $"El número de documento '{trimmed}' no cumple el formato válido para {type}.",
                nameof(number));
        }

        Type = type;
        Number = trimmed.ToUpperInvariant();
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex NumericOnlyRegex();

    [GeneratedRegex(@"^[A-Za-z0-9]+$")]
    private static partial Regex AlphanumericRegex();
}
