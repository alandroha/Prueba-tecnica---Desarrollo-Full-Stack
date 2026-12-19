using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Logistics.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Logistics.Infrastructure.Tests.Repositories;

public sealed class RepositoryAdaptersTests
{
    private static LogisticsDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<LogisticsDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new LogisticsDbContext(options);
    }

    [Fact]
    public async Task CityRepository_ShouldReturnOnlyActiveCitiesAndCheckExistence()
    {
        await using var context = CreateInMemoryContext(Guid.NewGuid().ToString());
        context.Cities.AddRange(
            new City("BOG", "Bogotá D.C.", "Bogotá D.C.", isActive: true),
            new City("MDE", "Medellín", "Antioquia", isActive: true),
            new City("OLD", "Inactiva", "N/A", isActive: false));
        await context.SaveChangesAsync();

        var repo = new CityRepository(context);
        var active = await repo.ListActiveAsync();

        Assert.Equal(2, active.Count);
        Assert.True(await repo.ExistsActiveAsync("BOG"));
        Assert.False(await repo.ExistsActiveAsync("OLD"));
    }

    [Fact]
    public async Task ParameterRepository_ShouldReadUpdatedParametersFromDatabase()
    {
        await using var context = CreateInMemoryContext(Guid.NewGuid().ToString());
        context.SystemParameters.AddRange(
            new SystemParameter("TARIFA_BASE", 55_000m, "Tarifa base modificada"),
            new SystemParameter("PESO_BASE_KG", 5m, "Peso base"),
            new SystemParameter("VALOR_KG_ADICIONAL", 2_500m, "Kg adicional"),
            new SystemParameter("TOPE_VALOR_DECLARADO", 1_500_000m, "Tope"),
            new SystemParameter("LIMITE_VOLUMEN_M3", 1.2m, "Volumen"),
            new SystemParameter("PORCENTAJE_IVA", 19m, "IVA"));
        context.DeclaredValueRanges.Add(new DeclaredValueRange("R1", 1m, 100_000m, 1.0m, isActive: true));
        await context.SaveChangesAsync();

        var repo = new ParameterRepository(context);
        var parameters = await repo.LoadLiquidationParametersAsync();
        var ranges = await repo.ListActiveDeclaredValueRangesAsync();

        Assert.Equal(55_000m, parameters.BaseRate);
        Assert.Equal(2_500m, parameters.AdditionalKgRate);
        Assert.Single(ranges);
    }
}
