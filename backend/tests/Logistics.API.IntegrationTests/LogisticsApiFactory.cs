using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.API.IntegrationTests;

public sealed class LogisticsApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"LogisticsIntegration_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<LogisticsDbContext>)
                         || d.ServiceType == typeof(IDbContextOptionsConfiguration<LogisticsDbContext>)
                         || d.ServiceType == typeof(LogisticsDbContext))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<LogisticsDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LogisticsDbContext>();
            db.Database.EnsureCreated();

            if (!db.Cities.Any())
            {
                db.Cities.AddRange(
                    new City("BOG", "Bogotá D.C.", "Bogotá D.C."),
                    new City("MDE", "Medellín", "Antioquia"));
            }

            if (!db.SystemParameters.Any())
            {
                db.SystemParameters.AddRange(
                    new SystemParameter("TARIFA_BASE", 45_000m, "Base"),
                    new SystemParameter("PESO_BASE_KG", 5m, "Peso base"),
                    new SystemParameter("VALOR_KG_ADICIONAL", 2_000m, "Kg adicional"),
                    new SystemParameter("TOPE_VALOR_DECLARADO", 1_500_000m, "Tope"),
                    new SystemParameter("LIMITE_VOLUMEN_M3", 1.2m, "Volumen"),
                    new SystemParameter("PORCENTAJE_IVA", 19m, "IVA"));
            }

            if (!db.DeclaredValueRanges.Any())
            {
                db.DeclaredValueRanges.AddRange(
                    new DeclaredValueRange("R1", 1m, 100_000m, 1.0m),
                    new DeclaredValueRange("R2", 100_001m, 500_000m, 1.5m),
                    new DeclaredValueRange("R3", 500_001m, 750_000m, 2.5m),
                    new DeclaredValueRange("R4", 750_001m, 1_000_000m, 3.0m),
                    new DeclaredValueRange("R5", 1_000_001m, 1_500_000m, 4.0m));
            }

            db.SaveChanges();
        });
    }
}
