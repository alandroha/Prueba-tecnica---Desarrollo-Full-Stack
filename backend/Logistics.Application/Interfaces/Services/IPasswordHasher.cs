namespace Logistics.Application.Interfaces.Services;

public interface IPasswordHasher
{
    // 🔹 [Oscar Herrera] Genera un hash criptográfico seguro a partir de una contraseña en texto plano.
    string Hash(string password);

    // 🔹 [Oscar Herrera] Verifica si una contraseña en texto plano coincide con el hash almacenado.
    bool Verify(string password, string passwordHash);
}
