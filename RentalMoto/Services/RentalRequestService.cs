using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Models;

namespace RentalMoto.Services;

/// <summary>
/// MODULE-01 (phan 2): Dat thue xe (UC-03).
/// </summary>
public class RentalRequestService
{
    private readonly ApplicationDbContext _context;

    public RentalRequestService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RentalRequest> CreateAsync(
        int customerId,
        int vehicleId,
        DateTime requestedStart,
        DateTime requestedEnd,
        RentalType rentalType = RentalType.DAILY)
    {
        if (requestedEnd <= requestedStart)
        {
            throw new InvalidStateException("Thời điểm trả xe phải sau thời điểm nhận xe");
        }

        var vehicle = await _context.Vehicles.FindAsync(vehicleId)
            ?? throw new NotFoundException($"Không tìm thấy xe với mã: {vehicleId}");

        var customer = await _context.Customers.FindAsync(customerId)
            ?? throw new NotFoundException($"Không tìm thấy khách hàng với mã: {customerId}");

        if (vehicle.Status != VehicleStatus.AVAILABLE)
        {
            throw new ConflictException($"Xe hiện không khả dụng để đặt thuê (trạng thái: {vehicle.Status})");
        }

        bool hasPending = await _context.RentalRequests.AnyAsync(r =>
            r.VehicleId == vehicleId && r.Status == RequestStatus.PENDING);

        if (hasPending)
        {
            throw new ConflictException("Xe hiện đang có yêu cầu đặt thuê chờ xác nhận");
        }

        bool hasOverlap = await _context.RentalRequests.AnyAsync(r =>
            r.VehicleId == vehicleId &&
            r.Status == RequestStatus.CONFIRMED &&
            r.RequestedStart < requestedEnd &&
            r.RequestedEnd > requestedStart);

        if (hasOverlap)
        {
            throw new ConflictException("Xe đã có người giữ chỗ trong khoảng thời gian yêu cầu");
        }

        var request = new RentalRequest
        {
            CustomerId = customerId,
            VehicleId = vehicleId,
            RequestedStart = requestedStart,
            RequestedEnd = requestedEnd,
            RentalType = rentalType,
            Status = RequestStatus.PENDING,
            CreatedAt = DateTime.Now,
        };

        _context.RentalRequests.Add(request);
        await _context.SaveChangesAsync();

        return request;
    }

    public async Task<List<RentalRequest>> FindByStatusAsync(RequestStatus? status)
    {
        var query = _context.RentalRequests
            .Include(r => r.Customer)
            .Include(r => r.Vehicle)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<RentalRequest> GetByIdAsync(int id)
    {
        return await _context.RentalRequests
            .Include(r => r.Customer)
            .Include(r => r.Vehicle)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new NotFoundException($"Không tìm thấy yêu cầu đặt thuê với mã: {id}");
    }

    public async Task CancelAsync(int id)
    {
        var request = await GetByIdAsync(id);
        if (request.Status != RequestStatus.PENDING)
        {
            throw new InvalidStateException("Chỉ có thể hủy yêu cầu đang ở trạng thái Chờ xác nhận");
        }
        request.Status = RequestStatus.CANCELLED;
        await _context.SaveChangesAsync();
    }
}
