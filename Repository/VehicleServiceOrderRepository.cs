using Microsoft.EntityFrameworkCore;
using VehicleServiceManagement.Api.DAL;
using VehicleServiceManagement.Api.IRepository;
using VehicleServiceManagement.Api.Models;

namespace VehicleServiceManagement.Api.Repository;

/// <summary>
/// EF Core implementation of <see cref="IVehicleServiceOrderRepository"/>.
/// </summary>
public class VehicleServiceOrderRepository : IVehicleServiceOrderRepository
{
    private readonly VehicleServiceDbContext _dbContext;

    public VehicleServiceOrderRepository(VehicleServiceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<VehicleServiceOrder>> GetAllAsync(ServiceStatus? status = null, string? registrationNumber = null)
    {
        IQueryable<VehicleServiceOrder> query = _dbContext.ServiceOrders.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(registrationNumber))
        {
            string normalized = registrationNumber.Trim().ToUpperInvariant();
            query = query.Where(o => o.RegistrationNumber.ToUpper().Contains(normalized));
        }

        return await query
            .OrderByDescending(o => o.ScheduledDate)
            .ToListAsync();
    }

    public async Task<VehicleServiceOrder?> GetByIdAsync(int id)
    {
        return await _dbContext.ServiceOrders.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<VehicleServiceOrder> AddAsync(VehicleServiceOrder order)
    {
        _dbContext.ServiceOrders.Add(order);
        await _dbContext.SaveChangesAsync();
        return order;
    }

    public async Task UpdateAsync(VehicleServiceOrder order)
    {
        _dbContext.ServiceOrders.Update(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(VehicleServiceOrder order)
    {
        _dbContext.ServiceOrders.Remove(order);
        await _dbContext.SaveChangesAsync();
    }
}
