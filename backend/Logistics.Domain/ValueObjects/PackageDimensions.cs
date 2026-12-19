namespace Logistics.Domain.ValueObjects;

public sealed record PackageDimensions
{
    public decimal LengthM { get; }
    public decimal WidthM { get; }
    public decimal HeightM { get; }
    public decimal VolumeM3 { get; }

    // 🔹 [Oscar Herrera] Valida que las dimensiones sean positivas y calcula el volumen total en metros cúbicos.
    public PackageDimensions(decimal lengthM, decimal widthM, decimal heightM)
    {
        if (lengthM <= 0)
            throw new ArgumentException("El largo debe ser mayor a 0.", nameof(lengthM));
        if (widthM <= 0)
            throw new ArgumentException("El ancho debe ser mayor a 0.", nameof(widthM));
        if (heightM <= 0)
            throw new ArgumentException("El alto debe ser mayor a 0.", nameof(heightM));

        LengthM = lengthM;
        WidthM = widthM;
        HeightM = heightM;
        VolumeM3 = Math.Round(lengthM * widthM * heightM, 4, MidpointRounding.AwayFromZero);
    }
}
