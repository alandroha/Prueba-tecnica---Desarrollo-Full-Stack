using Logistics.Domain.Entities;
using Logistics.Domain.Services;

namespace Logistics.Application.Interfaces.Repositories;

public interface IParameterRepository
{
    // 🔹 [Oscar Herrera] Carga los parámetros tarifarios y límites vigentes directamente desde la base de datos.
    Task<LiquidationParameters> LoadLiquidationParametersAsync(CancellationToken cancellationToken = default);

    // 🔹 [Oscar Herrera] Lista los rangos activos de recargo por valor declarado desde la base de datos.
    Task<IReadOnlyList<DeclaredValueRange>> ListActiveDeclaredValueRangesAsync(CancellationToken cancellationToken = default);
}
