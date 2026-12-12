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
    public const decimal LateFeePerHour = 20000m;

    private readonly ApplicationDbContext _context;

    public RentalContractService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Tinh tien du kien khi dat xe theo hinh thuc thue (Theo ngay / Theo gio).
    /// - Theo ngay: ban giao <= cung khung gio trong tuong lai (boi so 24h); qua khung gio tinh phi qua gio 20,000 VND/gio.
    /// - Theo gio: lam tron len theo tung gio, toi thieu 1 gio.
    /// </summary>
    public static (decimal baseFee, decimal overtimeFee, decimal totalFee, long overtimeHours) CalculateEstimate(
        Vehicle vehicle,
        RentalType rentalType,
        DateTime start,
        DateTime end)
    {
        if (end <= start)
        {
            return (0m, 0m, 0m, 0);
        }

        double totalHours = (end - start).TotalHours;

        if (rentalType == RentalType.HOURLY)
        {
            decimal hourlyPrice = vehicle.HourlyPrice ?? Math.Ceiling(vehicle.DailyPrice / 6m);
            long hours = Math.Max(1, (long)Math.Ceiling(totalHours));
            decimal baseFee = hourlyPrice * hours;
            return (baseFee, 0m, baseFee, 0);
        }

        if (totalHours <= 24.0)
        {
            return (vehicle.DailyPrice, 0m, vehicle.DailyPrice, 0);
        }

        long fullDays = (long)Math.Floor(totalHours / 24.0);
        double extraHours = totalHours - (fullDays * 24.0);
        long overtimeHours = extraHours > 0 ? (long)Math.Ceiling(extraHours) : 0;

        decimal dailyBaseFee = vehicle.DailyPrice * fullDays;
        decimal overtimeFee = LateFeePerHour * overtimeHours;
        return (dailyBaseFee, overtimeFee, dailyBaseFee + overtimeFee, overtimeHours);
    }

    // ---------------------------------------------------------------
    // MODULE-02: Lap hop dong thue xe tu yeu cau da xac nhan
    // ---------------------------------------------------------------
    public async Task<RentalContract> CreateContractAsync(int requestId, int staffId, decimal depositAmount)
    {
        if (depositAmount < 1000m || depositAmount % 1000m != 0m)
        {
            throw new InvalidStateException("Số tiền đặt cọc tối thiểu là 1,000 VND và phải là đơn vị hàng nghìn (chia hết cho 1,000 VND)");
        }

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
            RentalType = request.RentalType,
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

        if (actualReturnTime < contract.StartTime)
        {
            throw new InvalidStateException("Thời điểm trả xe thực tế không thể trước thời điểm nhận xe");
        }

        decimal damageFee = damageFeeInput ?? 0m;

        var (rentalFee, lateFee) = CalculateActualFees(contract, actualReturnTime);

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

    private static (decimal rentalFee, decimal lateFee) CalculateActualFees(RentalContract contract, DateTime actualReturnTime)
    {
        var vehicle = contract.Vehicle!;

        if (contract.RentalType == RentalType.HOURLY)
        {
            decimal hourlyPrice = vehicle.HourlyPrice ?? Math.Ceiling(vehicle.DailyPrice / 6m);
            DateTime effectiveEnd = actualReturnTime < contract.EndTime ? actualReturnTime : contract.EndTime;
            long usedHours = Math.Max(1, (long)Math.Ceiling((effectiveEnd - contract.StartTime).TotalHours));
            decimal rentalFee = hourlyPrice * usedHours;
            decimal lateFee = CalculateLateFee(contract.EndTime, actualReturnTime);
            return (rentalFee, lateFee);
        }

        // Thue theo ngay: han ban giao khong bi phat la <= cung thoi diem nhan xe sau so ngay thue
        long bookedDays = Math.Max(1, (long)Math.Floor((contract.EndTime - contract.StartTime).TotalHours / 24.0));
        DateTime dailyDeadline = contract.StartTime.AddDays(bookedDays);

        if (actualReturnTime <= dailyDeadline)
        {
            long usedDays = Math.Max(1, (long)Math.Ceiling((actualReturnTime - contract.StartTime).TotalHours / 24.0));
            usedDays = Math.Min(usedDays, bookedDays);
            return (vehicle.DailyPrice * usedDays, 0m);
        }

        decimal baseDailyFee = vehicle.DailyPrice * bookedDays;
        decimal overtimeLateFee = CalculateLateFee(dailyDeadline, actualReturnTime);
        return (baseDailyFee, overtimeLateFee);
    }

    /// <summary>
    /// Tinh phi tre han: neu tra xe sau gio hen thi tinh phi theo tung gio (lam tron len).
    /// </summary>
    private static decimal CalculateLateFee(DateTime expected, DateTime actual)
    {
        if (actual <= expected)
        {
            return 0m;
        }
        double lateHoursExact = (actual - expected).TotalHours;
        long lateHours = (long)Math.Ceiling(lateHoursExact);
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
