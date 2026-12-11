using Microsoft.EntityFrameworkCore;
using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.DAL;

/// <summary>
/// Data Access Layer (DAL) Entity Framework Core DbContext with pre-seeded sample records.
/// </summary>
public class VehicleServiceDbContext : DbContext
{
    public VehicleServiceDbContext(DbContextOptions<VehicleServiceDbContext> options)
        : base(options)
    {
    }

    public DbSet<VehicleServiceOrder> ServiceOrders => Set<VehicleServiceOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VehicleServiceOrder>().HasData(
            new VehicleServiceOrder
            {
                Id = 1,
                RegistrationNumber = "TN-01-AB-1234",
                OwnerName = "Suresh Kumar",
                ContactPhone = "9840112233",
                VehicleModel = "Hyundai Creta SX",
                ServiceType = "Full Periodic Maintenance",
                MechanicNotes = "Engine oil, oil filter, and air filter replacement.",
                EstimatedCost = 6500.00m,
                Status = ServiceStatus.InProgress,
                ScheduledDate = DateTime.UtcNow.Date,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            },
            new VehicleServiceOrder
            {
                Id = 2,
                RegistrationNumber = "TN-09-CD-5678",
                OwnerName = "Lakshmi Narayanan",
                ContactPhone = "9840445566",
                VehicleModel = "Honda City ZX",
                ServiceType = "Brake Pad & Wheel Alignment",
                MechanicNotes = "Inspect front brake pads and perform 4-wheel alignment.",
                EstimatedCost = 4200.00m,
                Status = ServiceStatus.Scheduled,
                ScheduledDate = DateTime.UtcNow.Date.AddDays(1),
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
            },
            new VehicleServiceOrder
            {
                Id = 3,
                RegistrationNumber = "KA-05-EF-9012",
                OwnerName = "Deepak Raj",
                ContactPhone = "9880778899",
                VehicleModel = "Tata Nexon EV",
                ServiceType = "Battery Diagnostics & AC Service",
                MechanicNotes = "Completed thermal cooling check and cabin filter change.",
                EstimatedCost = 3100.00m,
                Status = ServiceStatus.Completed,
                ScheduledDate = DateTime.UtcNow.Date.AddDays(-3),
                CreatedAtUtc = DateTime.UtcNow.AddDays(-5)
            }
        );
    }
}
