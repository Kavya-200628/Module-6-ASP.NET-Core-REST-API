using VehicleServiceManagement.Api.DTOs;
using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.Services;

public interface IVehicleServiceOrderService
{
    Task<IReadOnlyList<ServiceOrderResponseDto>> GetAllAsync(ServiceStatus? status = null, string? registrationNumber = null);
    Task<ServiceOrderResponseDto> GetByIdAsync(int id);
    Task<ServiceOrderResponseDto> CreateAsync(CreateServiceOrderDto dto);
    Task<ServiceOrderResponseDto> UpdateAsync(int id, UpdateServiceOrderDto dto);
    Task<ServiceOrderResponseDto> UpdateStatusAsync(int id, ServiceStatus newStatus);
    Task DeleteAsync(int id);
}
