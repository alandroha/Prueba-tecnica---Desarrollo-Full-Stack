using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Logistics.Infrastructure.Persistence.Repositories;

public sealed class ShipmentRepository(LogisticsDbContext context) : IShipmentRepository
{
    // 🔹 [Oscar Herrera] Inserta el envío en SQL Server y recupera el WaybillNumber consecutivo generado por la secuencia de BD.
    public async Task<Shipment> AddAsync(Shipment shipment, CancellationToken cancellationToken = default)
    {
        await context.Shipments.AddAsync(shipment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return shipment;
    }

    // 🔹 [Oscar Herrera] Consulta un envío por su número de remesa incluyendo sus ciudades de origen y destino en una sola consulta SQL.
    public async Task<Shipment?> FindByWaybillNumberAsync(
        long waybillNumber,
        CancellationToken cancellationToken = default)
    {
        return await context.Shipments
            .AsNoTracking()
            .Include(s => s.SenderCity)
            .Include(s => s.RecipientCity)
            .FirstOrDefaultAsync(s => s.WaybillNumber == waybillNumber, cancellationToken);
    }

    // 🔹 [Oscar Herrera] Obtiene todos los envíos con sus ciudades de origen y destino mediante Include en una sola consulta SQL.
    public async Task<IReadOnlyList<Shipment>> ListAllOrderedAsync(CancellationToken cancellationToken = default)
    {
        return await context.Shipments
            .AsNoTracking()
            .Include(s => s.SenderCity)
            .Include(s => s.RecipientCity)
            .OrderByDescending(s => s.WaybillNumber)
            .ToListAsync(cancellationToken);
    }
}
