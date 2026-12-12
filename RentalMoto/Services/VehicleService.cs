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

    public async Task<List<Vehicle>> FindByStatusAsync(VehicleStatus? status, string? type = null, string? brand = null)
    {
        var query = _context.Vehicles.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(v => v.Status == status.Value);

            // Xe dang co yeu cau dat thue (PENDING) khong con san sang de khach khac dat
            if (status.Value == VehicleStatus.AVAILABLE)
            {
                query = query.Where(v => !_context.RentalRequests.Any(r =>
                    r.VehicleId == v.Id && r.Status == RequestStatus.PENDING));
            }
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            string cleanType = type.Trim().ToLower();
            query = query.Where(v => v.Type != null && v.Type.ToLower() == cleanType);
        }

        if (!string.IsNullOrWhiteSpace(brand))
        {
            string cleanBrand = brand.Trim();
            query = query.Where(v =>
                v.Brand.Contains(cleanBrand) ||
                (v.Model != null && v.Model.Contains(cleanBrand)));
        }

        return await query.OrderBy(v => v.LicensePlate).ToListAsync();
    }

    public async Task<HashSet<int>> GetPendingVehicleIdsAsync()
    {
        var ids = await _context.RentalRequests
            .Where(r => r.Status == RequestStatus.PENDING)
            .Select(r => r.VehicleId)
            .Distinct()
            .ToListAsync();

        return ids.ToHashSet();
    }

    public async Task<bool> HasPendingRequestAsync(int vehicleId)
    {
        return await _context.RentalRequests.AnyAsync(r =>
            r.VehicleId == vehicleId && r.Status == RequestStatus.PENDING);
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        return await _context.Vehicles.FindAsync(id);
    }
}
