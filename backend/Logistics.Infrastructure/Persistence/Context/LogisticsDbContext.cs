using Logistics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Context;

public sealed class LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<SystemParameter> SystemParameters => Set<SystemParameter>();
    public DbSet<DeclaredValueRange> DeclaredValueRanges => Set<DeclaredValueRange>();
    public DbSet<Shipment> Shipments => Set<Shipment>();

    // 🔹 [Oscar Herrera] Aplica automáticamente todas las configuraciones de entidades (IEntityTypeConfiguration) del ensamblado.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogisticsDbContext).Assembly);
    }
}
