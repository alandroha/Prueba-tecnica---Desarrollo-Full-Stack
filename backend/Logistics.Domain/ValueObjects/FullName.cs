using System.Text.RegularExpressions;

namespace Logistics.Domain.ValueObjects;

public sealed partial record FullName
{
    public string FirstName { get; }
    public string? MiddleName { get; }
    public string LastName { get; }
    public string? SecondLastName { get; }

    // 🔹 [Oscar Herrera] Valida y construye las 4 casillas de nombre y apellido permitiendo únicamente letras, tildes y ñ.
    public FullName(
        string firstName,
        string? middleName,
        string lastName,
        string? secondLastName)
    {
        FirstName = ValidateRequiredLetters(firstName, nameof(firstName), "El primer nombre");
        MiddleName = ValidateOptionalLetters(middleName, nameof(middleName), "El segundo nombre");
        LastName = ValidateRequiredLetters(lastName, nameof(lastName), "El primer apellido");
        SecondLastName = ValidateOptionalLetters(secondLastName, nameof(secondLastName), "El segundo apellido");
    }

    // 🔹 [Oscar Herrera] Retorna el nombre completo formateado sin espacios sobrantes para Remesa y Factura.
    public override string ToString()
    {
        var parts = new[] { FirstName, MiddleName, LastName, SecondLastName }
            .Where(p => !string.IsNullOrWhiteSpace(p));
        return string.Join(" ", parts);
    }

    // 🔹 [Oscar Herrera] Verifica que un campo obligatorio de nombre/apellido contenga solo letras válidas.
    private static string ValidateRequiredLetters(string value, string paramName, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{label} es obligatorio.", paramName);

        var trimmed = value.Trim();
        if (!LettersRegex().IsMatch(trimmed))
            throw new ArgumentException($"{label} solo permite letras (incluyendo tildes y ñ).", paramName);

        return trimmed;
    }

    // 🔹 [Oscar Herrera] Verifica que un campo opcional de nombre/apellido, si tiene valor, contenga solo letras válidas.
    private static string? ValidateOptionalLetters(string? value, string paramName, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (!LettersRegex().IsMatch(trimmed))
            throw new ArgumentException($"{label} solo permite letras (incluyendo tildes y ñ).", paramName);

        return trimmed;
    }

    [GeneratedRegex(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ\s]+$")]
    private static partial Regex LettersRegex();
}
