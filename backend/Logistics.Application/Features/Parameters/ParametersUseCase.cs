using Logistics.Application.DTOs.Parameters;
using Logistics.Application.Interfaces.Repositories;

namespace Logistics.Application.Features.Parameters;

public sealed class ParametersUseCase(IParameterRepository parameterRepository)
{
    // 🔹 [Oscar Herrera] Consulta en vivo los límites (volumen, valor declarado) y tarifas vigentes desde la base de datos.
    public async Task<LiquidationParametersResponse> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var parameters = await parameterRepository.LoadLiquidationParametersAsync(cancellationToken);
        var ranges = await parameterRepository.ListActiveDeclaredValueRangesAsync(cancellationToken);

        return new LiquidationParametersResponse(
            BaseRate: parameters.BaseRate,
            BaseWeightKg: parameters.BaseWeightKg,
            AdditionalKgRate: parameters.AdditionalKgRate,
            MaxDeclaredValue: parameters.MaxDeclaredValue,
            MaxVolumeM3: parameters.MaxVolumeM3,
            VatPercentage: parameters.VatPercentage,
            DeclaredValueRanges: ranges
                .Select(r => new DeclaredValueRangeResponse(r.Code, r.MinValue, r.MaxValue, r.SurchargePercentage))
                .ToList());
    }
}
