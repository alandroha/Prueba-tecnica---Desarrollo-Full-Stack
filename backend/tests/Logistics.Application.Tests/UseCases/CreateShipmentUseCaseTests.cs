using Logistics.Application.DTOs.Shipments;
using Logistics.Application.Features.Shipments;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Validators;
using Logistics.Domain.Entities;
using Logistics.Domain.Exceptions;
using Logistics.Domain.Services;
using Xunit;

namespace Logistics.Application.Tests.UseCases;

public sealed class CreateShipmentUseCaseTests
{
    // 🔹 [Oscar Herrera] Verifica que el caso de uso valide, liquide en el Dominio y persista el envío usando puertos en memoria.
    [Fact]
    public async Task ExecuteAsync_ValidRequest_ShouldLiquidateAndPersistThroughPorts()
    {
        var shipmentRepo = new InMemoryShipmentRepository();
        var useCase = new CreateShipmentUseCase(
            new CreateShipmentRequestValidator(),
            new InMemoryCityRepository(),
            new InMemoryParameterRepository(),
            shipmentRepo,
            new LiquidationDomainService());

        var request = BuildRequest(weightKg: 8m, lengthM: 0.5m, widthM: 0.5m, heightM: 0.4m, declaredValue: 600_000m);

        var response = await useCase.ExecuteAsync(request, Guid.NewGuid());

        Assert.Equal(1000001L, response.WaybillNumber);
        Assert.Equal(0.100m, response.VolumeM3);
        Assert.Equal(51_000.00m, response.GrossValue);
        Assert.Equal(1_275.00m, response.DeclaredValueCharge);
        Assert.Equal(52_275.00m, response.Subtotal);
        Assert.Equal(9_932.25m, response.VatAmount);
        Assert.Equal(62_207.25m, response.TotalAmount);
        Assert.Single(shipmentRepo.SavedShipments);
    }

    [Fact]
    public async Task ExecuteAsync_WhenDeclaredValueExceedsLimit_ShouldThrowBusinessRuleException()
    {
        var useCase = new CreateShipmentUseCase(
            new CreateShipmentRequestValidator(),
            new InMemoryCityRepository(),
            new InMemoryParameterRepository(),
            new InMemoryShipmentRepository(),
            new LiquidationDomainService());

        var request = BuildRequest(weightKg: 4m, lengthM: 0.4m, widthM: 0.3m, heightM: 0.2m, declaredValue: 1_500_001m);

        await Assert.ThrowsAsync<BusinessRuleException>(() => useCase.ExecuteAsync(request));
    }

    internal static CreateShipmentRequest BuildRequest(
        decimal weightKg,
        decimal lengthM,
        decimal widthM,
        decimal heightM,
        decimal declaredValue) =>
        new()
        {
            Sender = new ParticipantRequest
            {
                DocumentType = "CC",
                DocumentNumber = "10203040",
                FirstName = "Carlos",
                MiddleName = "Andrés",
                LastName = "Gómez",
                SecondLastName = "Pérez",
                CityCode = "BOG",
                Address = "Calle 100 # 15-20",
                Phone = "3101234567"
            },
            Recipient = new ParticipantRequest
            {
                DocumentType = "CC",
                DocumentNumber = "50607080",
                FirstName = "María",
                MiddleName = null,
                LastName = "López",
                SecondLastName = null,
                CityCode = "MDE",
                Address = "Carrera 43A # 14-20",
                Phone = "3209876543"
            },
            Package = new PackageRequest
            {
                LengthM = lengthM,
                WidthM = widthM,
                HeightM = heightM,
                WeightKg = weightKg,
                DeclaredValue = declaredValue
            }
        };

    internal sealed class InMemoryShipmentRepository : IShipmentRepository
    {
        private long _sequence = 1000000;
        public List<Shipment> SavedShipments { get; } = [];

        public Task<Shipment> AddAsync(Shipment shipment, CancellationToken cancellationToken = default)
        {
            var nextNumber = Interlocked.Increment(ref _sequence);
            typeof(Shipment).GetProperty(nameof(Shipment.WaybillNumber))!.SetValue(shipment, nextNumber);
            SavedShipments.Add(shipment);
            return Task.FromResult(shipment);
        }

        public Task<Shipment?> FindByWaybillNumberAsync(long waybillNumber, CancellationToken cancellationToken = default) =>
            Task.FromResult(SavedShipments.FirstOrDefault(s => s.WaybillNumber == waybillNumber));

        public Task<IReadOnlyList<Shipment>> ListAllOrderedAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Shipment>>(SavedShipments.OrderByDescending(s => s.WaybillNumber).ToList());
    }

    internal sealed class InMemoryCityRepository : ICityRepository
    {
        private static readonly IReadOnlyList<City> Cities =
        [
            new City("BOG", "Bogotá D.C.", "Bogotá D.C."),
            new City("MDE", "Medellín", "Antioquia")
        ];

        public Task<IReadOnlyList<City>> ListActiveAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Cities);

        public Task<bool> ExistsActiveAsync(string code, CancellationToken cancellationToken = default) =>
            Task.FromResult(Cities.Any(c => c.Code == code && c.IsActive));
    }

    internal sealed class InMemoryParameterRepository : IParameterRepository
    {
        public Task<LiquidationParameters> LoadLiquidationParametersAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new LiquidationParameters(45_000m, 5m, 2_000m, 1_500_000m, 1.2m, 19m));

        public Task<IReadOnlyList<DeclaredValueRange>> ListActiveDeclaredValueRangesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DeclaredValueRange>>(
            [
                new DeclaredValueRange("R1", 1m, 100_000m, 1.0m),
                new DeclaredValueRange("R2", 100_001m, 500_000m, 1.5m),
                new DeclaredValueRange("R3", 500_001m, 750_000m, 2.5m),
                new DeclaredValueRange("R4", 750_001m, 1_000_000m, 3.0m),
                new DeclaredValueRange("R5", 1_000_001m, 1_500_000m, 4.0m),
            ]);
    }
}
