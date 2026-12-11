using System.ComponentModel.DataAnnotations;

namespace VehicleServiceManagement.Api.DTOs;

public class CreateServiceOrderDto
{
    [Required(ErrorMessage = "Vehicle registration number is required.")]
    [MaxLength(20)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Owner name is required.")]
    [MaxLength(100)]
    public string OwnerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Contact phone is required.")]
    [Phone]
    [MaxLength(15)]
    public string ContactPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vehicle model is required.")]
    [MaxLength(80)]
    public string VehicleModel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Service type is required.")]
    [MaxLength(100)]
    public string ServiceType { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MechanicNotes { get; set; }

    [Range(0, 100000, ErrorMessage = "Estimated cost must be between 0 and 100,000.")]
    public decimal EstimatedCost { get; set; }

    [Required]
    public DateTime ScheduledDate { get; set; }
}
