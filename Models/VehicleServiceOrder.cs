using System.ComponentModel.DataAnnotations;

namespace VehicleServiceManagement.Api.Models;

/// <summary>
/// Domain entity representing a vehicle maintenance or repair service order.
/// </summary>
public class VehicleServiceOrder
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string OwnerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string ContactPhone { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string VehicleModel { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ServiceType { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MechanicNotes { get; set; }

    public decimal EstimatedCost { get; set; }

    public ServiceStatus Status { get; set; } = ServiceStatus.Scheduled;

    public DateTime ScheduledDate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
