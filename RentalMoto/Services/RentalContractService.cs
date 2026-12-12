using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Models;

namespace RentalMoto.Services;

/// <summary>
/// MODULE-02: Lap hop dong & thanh toan coc (UC-04).
/// MODULE-03: Tra xe & tinh phi phat sinh (UC-05).
/// </summary>
public class RentalContractService
{
    private static readonly decimal LateFeePerHour = 20000m;

    private readonly ApplicationDbContext _context;

    public RentalContractService(ApplicationDbContext context)
    {
        _context = context;
    }

    // ---------------------------------------------------------------
    // MODULE-02: Lap hop dong thue xe tu yeu cau da xac nhan
    // ---------------------------------------------------------------
    public async Task<RentalContract> CreateContractAsync(int requestId, int staffId, decimal depositAmount)
    {
        var request = await _context.RentalRequests
            .Include(r => r.Vehicle)
            .Include(r => r.Customer)
            .FirstOrDefaultAsync(r => r.Id == requestId)
            ?? throw new NotFoundException($"Không tìm thấy yêu cầu đặt thuê với mã: {requestId}");

        if (request.Status != RequestStatus.PENDING)
        {
            throw new InvalidStateException("Yêu cầu đặt thuê không ở trạng thái Chờ xác nhận");
        }

        var staff = await _context.Users.FindAsync(staffId)
            ?? throw new NotFoundException($"Không tìm thấy nhân viên với mã: {staffId}");

        var vehicle = request.Vehicle!;
        if (vehicle.Status != VehicleStatus.AVAILABLE)
        {
            throw new InvalidStateException("Xe không còn khả dụng để lập hợp đồng");
        }

        var contract = new RentalContract
        {
            RequestId = request.Id,
            CustomerId = request.CustomerId,
            VehicleId = request.VehicleId,
            StaffId = staffId,
            StartTime = request.RequestedStart,
            EndTime = request.RequestedEnd,
            DepositAmount = depositAmount,
            Status = ContractStatus.ACTIVE,
        };
        _context.RentalContracts.Add(contract);

        vehicle.Status = VehicleStatus.RENTED;
        request.Status = RequestStatus.CONFIRMED;

        await _context.SaveChangesAsync();

        _context.Payments.Add(new Payment
        {
            ContractId = contract.Id,
            Amount = depositAmount,
            PaymentType = PaymentType.DEPOSIT,
            PaymentMethod = "CASH",
        });
        await _context.SaveChangesAsync();

        return contract;
    }

    // ---------------------------------------------------------------
    // MODULE-03: Xu ly tra xe, tinh phi thue thuc te va phi tre han
    // ---------------------------------------------------------------
    public async Task<(decimal rentalFee, decimal lateFee, decimal refundAmount)> ProcessReturnAsync(
        int contractId, DateTime actualReturnTime, decimal? damageFeeInput)
    {
        var contract = await _context.RentalContracts
            .Include(c => c.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == contractId)
            ?? throw new NotFoundException($"Không tìm thấy hợp đồng với mã: {contractId}");

        if (contract.Status != ContractStatus.ACTIVE)
        {
            throw new InvalidStateException("Hợp đồng không ở trạng thái Đang hoạt động");
        }

        decimal damageFee = damageFeeInput ?? 0m;

        decimal rentalFee = CalculateRentalFee(contract, actualReturnTime);
        decimal lateFee = CalculateLateFee(contract.EndTime, actualReturnTime);

        decimal refundAmount = contract.DepositAmount - lateFee - damageFee;
        if (refundAmount < 0)
        {
            refundAmount = 0;
        }

        contract.ActualReturnTime = actualReturnTime;
        contract.DamageFee = damageFee > 0 ? damageFee : null;
        contract.Status = ContractStatus.COMPLETED;

        var vehicle = contract.Vehicle!;
        vehicle.Status = damageFee > 0 ? VehicleStatus.MAINTENANCE : VehicleStatus.AVAILABLE;

        await _context.SaveChangesAsync();

        _context.Payments.Add(new Payment
        {
            ContractId = contract.Id,
            Amount = refundAmount,
            PaymentType = PaymentType.REFUND,
            PaymentMethod = "CASH",
        });
        await _context.SaveChangesAsync();

        return (rentalFee, lateFee, refundAmount);
    }

    /// <summary>
    /// Tinh tien thue theo thoi gian su dung thuc te (tinh theo ngay, lam tron len).
    /// </summary>
    private static decimal CalculateRentalFee(RentalContract contract, DateTime actualReturnTime)
    {
        double usedHours = (actualReturnTime - contract.StartTime).TotalHours;
        long usedDays = Math.Max(1, (long)Math.Ceiling(usedHours / 24));
        return contract.Vehicle!.DailyPrice * usedDays;
    }

    /// <summary>
    /// Tinh phi tre han: neu tra xe sau gio hen thi tinh phi theo tung gio le (lam tron len).
    /// </summary>
    private static decimal CalculateLateFee(DateTime expected, DateTime actual)
    {
        if (actual <= expected)
        {
            return 0m;
        }
        double lateHoursExact = (actual - expected).TotalHours;
        long lateHours = (long)Math.Floor(lateHoursExact) + 1;
        return LateFeePerHour * lateHours;
    }

    public async Task<RentalContract> GetByIdAsync(int id)
    {
        return await _context.RentalContracts
            .Include(c => c.Customer)
            .Include(c => c.Vehicle)
            .Include(c => c.Staff)
            .FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Không tìm thấy hợp đồng với mã: {id}");
    }

    public async Task<List<RentalContract>> FindAllAsync()
    {
        return await _context.RentalContracts
            .Include(c => c.Customer)
            .Include(c => c.Vehicle)
            .Include(c => c.Staff)
            .OrderByDescending(c => c.Id)
            .ToListAsync();
    }
}
