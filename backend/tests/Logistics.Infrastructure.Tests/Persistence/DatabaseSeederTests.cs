using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Seed;
using Logistics.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Logistics.Infrastructure.Tests.Persistence;

public sealed class DatabaseSeederTests
{
    private static LogisticsDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<LogisticsDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new LogisticsDbContext(options);
    }

    // 🔹 [Oscar Herrera] Verifica que el Data Seeding sea idempotente: inserta usuario con hash PBKDF2 si no existe y no lo sobrescribe.
    [Fact]
    public async Task SeedAsync_WhenRunTwice_ShouldBeIdempotentAndNotOverwriteUser()
    {
        await using var context = CreateInMemoryContext(Guid.NewGuid().ToString());
        var hasher = new Pbkdf2PasswordHasher();
        var seeder = new DatabaseSeeder(context, hasher, NullLogger<DatabaseSeeder>.Instance);

        await seeder.SeedAsync();
        var firstUser = await context.Users.SingleAsync(u => u.Username == DatabaseSeeder.DefaultUsername);
        var originalId = firstUser.Id;
        var originalHash = firstUser.PasswordHash;

        await seeder.SeedAsync();
        var usersCount = await context.Users.CountAsync();
        var secondRead = await context.Users.SingleAsync();

        Assert.Equal(1, usersCount);
        Assert.Equal(originalId, secondRead.Id);
        Assert.Equal(originalHash, secondRead.PasswordHash);
        Assert.True(hasher.Verify(DatabaseSeeder.DefaultPassword, secondRead.PasswordHash));
    }

    [Fact]
    public void PasswordHasher_ShouldVerifyCorrectPasswordAndRejectWrongOne()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.Hash("Logistica2026!");

        Assert.True(hasher.Verify("Logistica2026!", hash));
        Assert.False(hasher.Verify("ClaveIncorrecta", hash));
    }
}
