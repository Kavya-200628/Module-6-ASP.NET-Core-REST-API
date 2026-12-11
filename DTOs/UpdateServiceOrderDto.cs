using System.ComponentModel.DataAnnotations;
using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.DTOs;

public class UpdateServiceOrderDto
{
    [Required]
    [MaxLength(100)]
    public string ServiceType { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MechanicNotes { get; set; }

    [Range(0, 100000)]
    public decimal EstimatedCost { get; set; }

    [Required]
    public ServiceStatus Status { get; set; }

    [Required]
    public DateTime ScheduledDate { get; set; }
}
