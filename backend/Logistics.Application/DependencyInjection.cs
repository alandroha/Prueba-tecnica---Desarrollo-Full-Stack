using Logistics.Application.Features.Authentication;
using Logistics.Application.Features.Billing;
using Logistics.Application.Features.Cities;
using Logistics.Application.Features.Parameters;
using Logistics.Application.Features.Reports;
using Logistics.Application.Features.Shipments;
using Logistics.Application.Validators;
using Logistics.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Logistics.Application;

public static class DependencyInjection
{
    // 🔹 [Oscar Herrera] Registra en el contenedor de dependencias los casos de uso, validadores y servicios de dominio de la capa de Aplicación.
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<LiquidationDomainService>();
        services.AddSingleton<CreateShipmentRequestValidator>();

        services.AddScoped<LoginUseCase>();
        services.AddScoped<CreateShipmentUseCase>();
        services.AddScoped<CitiesUseCase>();
        services.AddScoped<ParametersUseCase>();
        services.AddScoped<WaybillDocumentUseCase>();
        services.AddScoped<InvoiceDocumentUseCase>();
        services.AddScoped<SalesReportUseCase>();

        return services;
    }
}
