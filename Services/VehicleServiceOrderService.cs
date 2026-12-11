using VehicleServiceManagement.Api.DTOs;
using VehicleServiceManagement.Api.Exceptions;
using VehicleServiceManagement.Api.IRepository;
using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.Services;

/// <summary>
/// Business logic layer coordinating DTO mapping, validation, and repository calls.
/// </summary>
public class VehicleServiceOrderService : IVehicleServiceOrderService
{
    private readonly IVehicleServiceOrderRepository _repository;

    public VehicleServiceOrderService(IVehicleServiceOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ServiceOrderResponseDto>> GetAllAsync(ServiceStatus? status = null, string? registrationNumber = null)
    {
        var orders = await _repository.GetAllAsync(status, registrationNumber);
        return orders.Select(MapToDto).ToList();
    }

    public async Task<ServiceOrderResponseDto> GetByIdAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id)
            ?? throw new ServiceOrderNotFoundException(id);

        return MapToDto(order);
    }

    public async Task<ServiceOrderResponseDto> CreateAsync(CreateServiceOrderDto dto)
    {
        var entity = new VehicleServiceOrder
        {
            RegistrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant(),
            OwnerName = dto.OwnerName.Trim(),
            ContactPhone = dto.ContactPhone.Trim(),
            VehicleModel = dto.VehicleModel.Trim(),
            ServiceType = dto.ServiceType.Trim(),
            MechanicNotes = dto.MechanicNotes?.Trim(),
            EstimatedCost = dto.EstimatedCost,
            Status = ServiceStatus.Scheduled,
            ScheduledDate = dto.ScheduledDate,
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity);
        return MapToDto(created);
    }

    public async Task<ServiceOrderResponseDto> UpdateAsync(int id, UpdateServiceOrderDto dto)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new ServiceOrderNotFoundException(id);

        existing.ServiceType = dto.ServiceType.Trim();
        existing.MechanicNotes = dto.MechanicNotes?.Trim();
        existing.EstimatedCost = dto.EstimatedCost;
        existing.Status = dto.Status;
        existing.ScheduledDate = dto.ScheduledDate;

        await _repository.UpdateAsync(existing);
        return MapToDto(existing);
    }

    public async Task<ServiceOrderResponseDto> UpdateStatusAsync(int id, ServiceStatus newStatus)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new ServiceOrderNotFoundException(id);

        existing.Status = newStatus;
        await _repository.UpdateAsync(existing);
        return MapToDto(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id)
            ?? throw new ServiceOrderNotFoundException(id);

        await _repository.DeleteAsync(existing);
    }

    private static ServiceOrderResponseDto MapToDto(VehicleServiceOrder order) =>
        new(
            order.Id,
            order.RegistrationNumber,
            order.OwnerName,
            order.ContactPhone,
            order.VehicleModel,
            order.ServiceType,
            order.MechanicNotes,
            order.EstimatedCost,
            order.Status.ToString(),
            order.ScheduledDate,
            order.CreatedAtUtc
        );
}
