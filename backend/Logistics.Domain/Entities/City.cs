namespace Logistics.Domain.Entities;

public sealed class City
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private City() { }

    // 🔹 [Oscar Herrera] Construye una instancia válida del catálogo de ciudades capitales.
    public City(string code, string name, string department, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("El código de la ciudad es obligatorio.", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre de la ciudad es obligatorio.", nameof(name));

        Code = code.Trim();
        Name = name.Trim();
        Department = department.Trim();
        IsActive = isActive;
    }
}
