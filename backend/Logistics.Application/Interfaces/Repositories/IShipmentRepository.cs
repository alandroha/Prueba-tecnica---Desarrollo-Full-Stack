using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces.Repositories;

public interface IShipmentRepository
{
    // 🔹 [Oscar Herrera] Persiste un nuevo envío y retorna la entidad con el número de remesa asignado por la BD.
    Task<Shipment> AddAsync(Shipment shipment, CancellationToken cancellationToken = default);

    // 🔹 [Oscar Herrera] Consulta un envío por su número de remesa de forma asíncrona sin seguimiento de cambios.
    Task<Shipment?> FindByWaybillNumberAsync(long waybillNumber, CancellationToken cancellationToken = default);

    // 🔹 [Oscar Herrera] Lista todos los envíos registrados ordenados del más reciente al más antiguo para el reporte de ventas.
    Task<IReadOnlyList<Shipment>> ListAllOrderedAsync(CancellationToken cancellationToken = default);
}
