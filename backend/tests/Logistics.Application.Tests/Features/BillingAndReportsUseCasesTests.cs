using Logistics.Application.Features.Billing;
using Logistics.Application.Features.Reports;
using Logistics.Application.Features.Shipments;
using Logistics.Application.Tests.UseCases;
using Logistics.Application.Validators;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Xunit;

namespace Logistics.Application.Tests.Features;

public sealed class BillingAndReportsUseCasesTests
{
    // 🔹 [Oscar Herrera] Verifica que la factura generada siempre se emita a nombre del remitente.
    [Fact]
    public async Task InvoiceUseCase_ShouldAlwaysBillToSender()
    {
        var shipmentRepo = new CreateShipmentUseCaseTests.InMemoryShipmentRepository();
        var createUseCase = new CreateShipmentUseCase(
            new CreateShipmentRequestValidator(),
            new CreateShipmentUseCaseTests.InMemoryCityRepository(),
            new CreateShipmentUseCaseTests.InMemoryParameterRepository(),
            shipmentRepo,
            new LiquidationDomainService());

        var created = await createUseCase.ExecuteAsync(
            CreateShipmentUseCaseTests.BuildRequest(
                weightKg: 4m,
                lengthM: 0.4m,
                widthM: 0.3m,
                heightM: 0.2m,
                declaredValue: 80_000m));

        var invoiceUseCase = new InvoiceDocumentUseCase(shipmentRepo);
        var invoice = await invoiceUseCase.ExecuteAsync(created.WaybillNumber);

        Assert.Equal("Carlos Andrés Gómez Pérez", invoice.BilledTo.FullName);
        Assert.Equal("10203040", invoice.BilledTo.DocumentNumber);
        Assert.Equal(54_085.50m, invoice.TotalAmount);
    }

    [Fact]
    public async Task WaybillUseCase_WhenWaybillNotFound_ShouldThrowNotFoundDomainException()
    {
        var waybillUseCase = new WaybillDocumentUseCase(new CreateShipmentUseCaseTests.InMemoryShipmentRepository());

        await Assert.ThrowsAsync<NotFoundDomainException>(() => waybillUseCase.ExecuteAsync(9999999L));
    }

    [Fact]
    public async Task SalesReportUseCase_ShouldReturnShipmentsOrderedDescending()
    {
        var shipmentRepo = new CreateShipmentUseCaseTests.InMemoryShipmentRepository();
        var createUseCase = new CreateShipmentUseCase(
            new CreateShipmentRequestValidator(),
            new CreateShipmentUseCaseTests.InMemoryCityRepository(),
            new CreateShipmentUseCaseTests.InMemoryParameterRepository(),
            shipmentRepo,
            new LiquidationDomainService());

        await createUseCase.ExecuteAsync(CreateShipmentUseCaseTests.BuildRequest(4m, 0.4m, 0.3m, 0.2m, 80_000m));
        await createUseCase.ExecuteAsync(CreateShipmentUseCaseTests.BuildRequest(8m, 0.5m, 0.5m, 0.4m, 600_000m));

        var reportUseCase = new SalesReportUseCase(shipmentRepo);
        var report = await reportUseCase.ExecuteAsync();

        Assert.Equal(2, report.Count);
        Assert.Equal(1000002L, report[0].WaybillNumber);
        Assert.Equal(1000001L, report[1].WaybillNumber);
    }
}
