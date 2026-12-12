using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Models;

namespace RentalMoto.Services;

/// <summary>
/// MODULE-01 (phan 1): Tim kiem xe theo tinh trang (UC-02).
/// </summary>
public class VehicleService
{
    private readonly ApplicationDbContext _context;

    public VehicleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Vehicle>> FindByStatusAsync(VehicleStatus? status, string? type = null)
    {
        var query = _context.Vehicles.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(v => v.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(v => v.Type != null && v.Type.ToLower() == type.ToLower());
        }

        return await query.OrderBy(v => v.LicensePlate).ToListAsync();
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        return await _context.Vehicles.FindAsync(id);
    }
}
