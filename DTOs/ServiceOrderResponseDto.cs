namespace VehicleServiceManagement.Api.DTOs;

public record ServiceOrderResponseDto(
    int Id,
    string RegistrationNumber,
    string OwnerName,
    string ContactPhone,
    string VehicleModel,
    string ServiceType,
    string? MechanicNotes,
    decimal EstimatedCost,
    string Status,
    DateTime ScheduledDate,
    DateTime CreatedAtUtc
);
