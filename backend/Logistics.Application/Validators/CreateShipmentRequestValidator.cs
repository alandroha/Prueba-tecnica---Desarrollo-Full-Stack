using System.Text.RegularExpressions;
using Logistics.Application.DTOs.Shipments;
using Logistics.Domain.Enums;

namespace Logistics.Application.Validators;

public sealed partial class CreateShipmentRequestValidator
{
    // 🔹 [Oscar Herrera] Revalida en el backend todas las reglas estrictas de tipo de carácter y obligatoriedad para remitente, destinatario y paquete.
    public void Validate(CreateShipmentRequest request)
    {
        if (request is null)
            throw new ArgumentException("La solicitud de envío es obligatoria.");

        ValidateParticipant(request.Sender, "Remitente");
        ValidateParticipant(request.Recipient, "Destinatario");
        ValidatePackage(request.Package);
    }

    // 🔹 [Oscar Herrera] Valida documento, las 4 casillas de nombres/apellidos, ciudad, dirección y teléfono de un participante.
    private static void ValidateParticipant(ParticipantRequest participant, string roleLabel)
    {
        if (participant is null)
            throw new ArgumentException($"Los datos de {roleLabel} son obligatorios.");

        if (!Enum.TryParse<DocumentType>(participant.DocumentType?.Trim(), ignoreCase: true, out var docType))
            throw new ArgumentException($"{roleLabel}: el tipo de documento debe ser CC, CE, NIT o Pasaporte.");

        var docNumber = participant.DocumentNumber?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(docNumber))
            throw new ArgumentException($"{roleLabel}: el número de documento es obligatorio.");

        var validDoc = docType switch
        {
            DocumentType.CC or DocumentType.NIT => DigitsOnlyRegex().IsMatch(docNumber),
            DocumentType.CE or DocumentType.Pasaporte => AlphanumericOnlyRegex().IsMatch(docNumber),
            _ => false
        };

        if (!validDoc)
            throw new ArgumentException($"{roleLabel}: el número de documento no cumple el formato permitido para {docType}.");

        ValidateLetters(participant.FirstName, $"{roleLabel}: el primer nombre", required: true);
        ValidateLetters(participant.MiddleName, $"{roleLabel}: el segundo nombre", required: false);
        ValidateLetters(participant.LastName, $"{roleLabel}: el primer apellido", required: true);
        ValidateLetters(participant.SecondLastName, $"{roleLabel}: el segundo apellido", required: false);

        if (string.IsNullOrWhiteSpace(participant.CityCode))
            throw new ArgumentException($"{roleLabel}: la ciudad es obligatoria.");

        var address = participant.Address?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(address) || !AddressRegex().IsMatch(address))
            throw new ArgumentException($"{roleLabel}: la dirección es obligatoria y solo permite caracteres alfanuméricos, # y -.");

        var phone = participant.Phone?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(phone) || !DigitsOnlyRegex().IsMatch(phone))
            throw new ArgumentException($"{roleLabel}: el teléfono es obligatorio y solo permite dígitos enteros sin letras ni espacios.");
    }

    // 🔹 [Oscar Herrera] Valida que las dimensiones, el peso y el valor declarado del paquete sean números positivos.
    private static void ValidatePackage(PackageRequest package)
    {
        if (package is null)
            throw new ArgumentException("Los datos del paquete son obligatorios.");

        if (package.LengthM <= 0 || package.WidthM <= 0 || package.HeightM <= 0)
            throw new ArgumentException("Las dimensiones (largo, ancho y alto) deben ser mayores a 0.");

        if (package.WeightKg <= 0)
            throw new ArgumentException("El peso del paquete debe ser mayor a 0 kg.");

        if (package.DeclaredValue <= 0 || package.DeclaredValue != decimal.Truncate(package.DeclaredValue))
            throw new ArgumentException("El valor declarado debe ser un número entero mayor a 0.");
    }

    // 🔹 [Oscar Herrera] Valida que un campo de nombre o apellido contenga únicamente letras (con tildes y ñ).
    private static void ValidateLetters(string? value, string fieldLabel, bool required)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
                throw new ArgumentException($"{fieldLabel} es obligatorio.");
            return;
        }

        if (!LettersOnlyRegex().IsMatch(value.Trim()))
            throw new ArgumentException($"{fieldLabel} solo permite letras (incluyendo tildes y ñ), sin números ni símbolos.");
    }

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$")]
    private static partial Regex LettersOnlyRegex();

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex DigitsOnlyRegex();

    [GeneratedRegex(@"^[A-Za-z0-9]+$")]
    private static partial Regex AlphanumericOnlyRegex();

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ0-9\s#\-.,]+$")]
    private static partial Regex AddressRegex();
}
