namespace Logistics.Domain.Entities;

public sealed class SystemParameter
{
    public string Key { get; private set; } = string.Empty;
    public decimal DecimalValue { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? Unit { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private SystemParameter() { }

    // 🔹 [Oscar Herrera] Construye un parámetro de negocio configurable desde base de datos.
    public SystemParameter(
        string key,
        decimal decimalValue,
        string description,
        string? unit = null,
        DateTime? updatedAt = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("La clave del parámetro es obligatoria.", nameof(key));

        Key = key.Trim();
        DecimalValue = decimalValue;
        Description = description.Trim();
        Unit = unit;
        UpdatedAt = updatedAt ?? DateTime.UtcNow;
    }
}
