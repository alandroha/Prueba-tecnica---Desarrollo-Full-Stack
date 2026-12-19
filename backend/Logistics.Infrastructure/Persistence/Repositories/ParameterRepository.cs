using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Domain.Services;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

public sealed class ParameterRepository(LogisticsDbContext context) : IParameterRepository
{
    // 🔹 [Oscar Herrera] Lee en vivo los parámetros tarifarios y límites desde dbo.ParametrosSistema sin caché estática.
    public async Task<LiquidationParameters> LoadLiquidationParametersAsync(CancellationToken cancellationToken = default)
    {
        var paramsDict = await context.SystemParameters
            .AsNoTracking()
            .ToDictionaryAsync(p => p.Key, p => p.DecimalValue, cancellationToken);

        return new LiquidationParameters(
            BaseRate: ReadRequired(paramsDict, "TARIFA_BASE"),
            BaseWeightKg: ReadRequired(paramsDict, "PESO_BASE_KG"),
            AdditionalKgRate: ReadRequired(paramsDict, "VALOR_KG_ADICIONAL"),
            MaxDeclaredValue: ReadRequired(paramsDict, "TOPE_VALOR_DECLARADO"),
            MaxVolumeM3: ReadRequired(paramsDict, "LIMITE_VOLUMEN_M3"),
            VatPercentage: ReadRequired(paramsDict, "PORCENTAJE_IVA"));
    }

    // 🔹 [Oscar Herrera] Consulta en vivo los rangos activos de recargo por valor declarado ordenados por monto mínimo.
    public async Task<IReadOnlyList<DeclaredValueRange>> ListActiveDeclaredValueRangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.DeclaredValueRanges
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.MinValue)
            .ToListAsync(cancellationToken);
    }

    // 🔹 [Oscar Herrera] Obtiene un parámetro obligatorio por clave o lanza excepción si falta en base de datos.
    private static decimal ReadRequired(IReadOnlyDictionary<string, decimal> dictionary, string key)
    {
        if (!dictionary.TryGetValue(key, out var value))
            throw new InvalidOperationException($"El parámetro de sistema '{key}' no está configurado en la base de datos.");
        return value;
    }
}
