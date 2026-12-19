namespace Logistics.Domain.Entities;

public sealed class DeclaredValueRange
{
    public string Code { get; private set; } = string.Empty;
    public decimal MinValue { get; private set; }
    public decimal MaxValue { get; private set; }
    public decimal SurchargePercentage { get; private set; }
    public bool IsActive { get; private set; }

    private DeclaredValueRange() { }

    // 🔹 [Oscar Herrera] Construye un rango tarifario de valor declarado validando límites no negativos.
    public DeclaredValueRange(
        string code,
        decimal minValue,
        decimal maxValue,
        decimal surchargePercentage,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código del rango es obligatorio.", nameof(code));
        if (minValue < 0 || maxValue < minValue)
            throw new ArgumentException("Los límites del rango de valor declarado son inválidos.");
        if (surchargePercentage < 0)
            throw new ArgumentException("El porcentaje de recargo no puede ser negativo.", nameof(surchargePercentage));

        Code = code.Trim();
        MinValue = minValue;
        MaxValue = maxValue;
        SurchargePercentage = surchargePercentage;
        IsActive = isActive;
    }

    // 🔹 [Oscar Herrera] Determina si un valor declarado se encuentra dentro del rango activo actual.
    public bool AppliesTo(decimal declaredValue) =>
        IsActive && declaredValue >= MinValue && declaredValue <= MaxValue;
}
