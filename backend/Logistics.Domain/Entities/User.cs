namespace Logistics.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { }

    // 🔹 [Oscar Herrera] Construye una instancia válida de User garantizando que username y hash no sean vacíos.
    public User(
        Guid id,
        string username,
        string fullName,
        string role,
        string passwordHash,
        bool isActive = true,
        DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("El nombre de usuario es obligatorio.", nameof(username));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de contraseña es obligatorio.", nameof(passwordHash));

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Username = username.Trim();
        FullName = fullName.Trim();
        Role = role.Trim();
        PasswordHash = passwordHash;
        IsActive = isActive;
        CreatedAt = createdAt ?? DateTime.UtcNow;
    }
}
