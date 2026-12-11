using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.IRepository;

/// <summary>
/// Repository interface abstracting persistence operations for vehicle service orders.
/// </summary>
public interface IVehicleServiceOrderRepository
{
    Task<IReadOnlyList<VehicleServiceOrder>> GetAllAsync(ServiceStatus? status = null, string? registrationNumber = null);
    Task<VehicleServiceOrder?> GetByIdAsync(int id);
    Task<VehicleServiceOrder> AddAsync(VehicleServiceOrder order);
    Task UpdateAsync(VehicleServiceOrder order);
    Task DeleteAsync(VehicleServiceOrder order);
}
