using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Logistics.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder(
    LogisticsDbContext context,
    IPasswordHasher passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    public const string DefaultUsername = "operador.logistica";
    public const string DefaultPassword = "Logistica2026!";

    // 🔹 [Oscar Herrera] Ejecuta el Data Seeding idempotente (solo-inserción): crea el usuario de prueba con contraseña hasheada únicamente si no existe.
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var userExists = await context.Users
            .AnyAsync(u => u.Username == DefaultUsername, cancellationToken);

        if (!userExists)
        {
            var passwordHash = passwordHasher.Hash(DefaultPassword);
            var user = new User(
                id: Guid.NewGuid(),
                username: DefaultUsername,
                fullName: "Operador Logístico Prueba",
                role: "CoordinadorLogistico",
                passwordHash: passwordHash,
                isActive: true,
                createdAt: DateTime.UtcNow);

            await context.Users.AddAsync(user, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Usuario inicial de prueba '{Username}' creado mediante Data Seeding.", DefaultUsername);
        }
    }
}
