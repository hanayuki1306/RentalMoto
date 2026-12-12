using Microsoft.EntityFrameworkCore;
using RentalMoto.Data;
using RentalMoto.Models;

namespace RentalMoto.Services;

public record ReturnCalculationResult(
    decimal RentalFee,
    decimal LateFee,
    decimal ServiceTotal,
    decimal DamageFee,
    decimal TotalCharge,
    decimal DepositAmount,
    decimal ServiceDue,
    decimal ServiceRefund,
    decimal AmountDue,
    decimal RefundAmount,
    VehicleStatus NewVehicleStatus,
    string? DamageReason);

/// <summary>
/// MODULE-02: Lap hop dong & thanh toan coc (UC-04).
/// MODULE-03: Tra xe, tinh phi phat sinh & xac nhan thanh toan (UC-05).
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

        var estimate = CalculateEstimate(vehicle, request.RentalType, request.RequestedStart, request.RequestedEnd);
        if (estimate.totalFee > 0m && depositAmount > estimate.totalFee)
        {
            throw new InvalidStateException($"Số tiền đặt cọc không được vượt quá tiền thuê dự kiến ({estimate.totalFee:N0} VND)");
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

        // Gom Contract + Vehicle + Request + Payment trong cung 1 transaction SaveChangesAsync
        _context.Payments.Add(new Payment
        {
            Contract = contract,
            Amount = depositAmount,
            PaymentType = PaymentType.DEPOSIT,
            PaymentMethod = "CASH",
        });

        await _context.SaveChangesAsync();

        return contract;
    }

    // ---------------------------------------------------------------
    // MODULE-03 (Buoc 1): Ghi nhan tra xe -> chuyen hop dong sang Cho thanh toan (PENDING_PAYMENT)
    // ---------------------------------------------------------------
    public async Task<ReturnCalculationResult> RecordReturnAsync(
        int contractId,
        DateTime actualReturnTime,
        decimal? damageFeeInput,
        VehicleStatus? postReturnVehicleStatus = null,
        string? damageReasonInput = null)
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
        if (damageFee < 0m)
        {
            throw new InvalidStateException("Phí hư hỏng không được âm");
        }
        if (damageFee > 0m && damageFee % 1000m != 0m)
        {
            throw new InvalidStateException("Phí hư hỏng phải là đơn vị hàng nghìn (chia hết cho 1,000 VND)");
        }

        VehicleStatus targetVehicleStatus;
        string? cleanDamageReason = null;

        if (damageFee > 0m)
        {
            cleanDamageReason = damageReasonInput?.Trim();
            if (string.IsNullOrWhiteSpace(cleanDamageReason))
            {
                throw new InvalidStateException("Vui lòng nhập lý do hư hại khi có thu phí bồi thường");
            }

            if (cleanDamageReason.Length > 500)
            {
                throw new InvalidStateException("Lý do hư hại tối đa 500 ký tự");
            }

            targetVehicleStatus = postReturnVehicleStatus ?? VehicleStatus.MAINTENANCE;
            if (targetVehicleStatus != VehicleStatus.MAINTENANCE && targetVehicleStatus != VehicleStatus.INACTIVE)
            {
                throw new InvalidStateException("Khi xe có hư hại, vui lòng chọn đưa xe vào Bảo trì hoặc Ngừng hoạt động");
            }
        }
        else
        {
            targetVehicleStatus = VehicleStatus.AVAILABLE;
        }

        contract.ActualReturnTime = actualReturnTime;
        contract.DamageFee = damageFee > 0m ? damageFee : null;
        contract.DamageReason = cleanDamageReason;
        contract.PostReturnVehicleStatus = targetVehicleStatus;
        contract.Status = ContractStatus.PENDING_PAYMENT;

        var vehicle = contract.Vehicle!;
        vehicle.Status = targetVehicleStatus;
        vehicle.StatusNote = damageFee > 0m
            ? $"{cleanDamageReason} (Khách bồi thường: {damageFee:N0} VND)"
            : null;

        await _context.SaveChangesAsync();

        return CalculateSettlement(contract);
    }

    // ---------------------------------------------------------------
    // MODULE-03 (Buoc 2): Xac nhan da thanh toan -> ghi Payments & chuyen COMPLETED
    // ---------------------------------------------------------------
    public async Task<ReturnCalculationResult> ConfirmPaymentAsync(int contractId, string paymentMethod = "CASH")
    {
        var contract = await _context.RentalContracts
            .Include(c => c.Vehicle)
            .FirstOrDefaultAsync(c => c.Id == contractId)
            ?? throw new NotFoundException($"Không tìm thấy hợp đồng với mã: {contractId}");

        if (contract.Status != ContractStatus.PENDING_PAYMENT)
        {
            throw new InvalidStateException("Hợp đồng không ở trạng thái Chờ thanh toán");
        }

        if (!contract.ActualReturnTime.HasValue)
        {
            throw new InvalidStateException("Hợp đồng chưa được ghi nhận thời điểm trả xe");
        }

        string normalizedMethod = string.Equals(paymentMethod, "TRANSFER", StringComparison.OrdinalIgnoreCase)
            ? "TRANSFER"
            : "CASH";

        var summary = CalculateSettlement(contract);
        var now = DateTime.Now;

        // 1. Ghi nhan thanh toan / hoan coc phan DICH VU THUE (khong gop tien hu hai)
        if (summary.ServiceDue > 0m)
        {
            _context.Payments.Add(new Payment
            {
                Contract = contract,
                Amount = summary.ServiceDue,
                PaymentType = PaymentType.FINAL,
                PaymentMethod = normalizedMethod,
                PaymentTime = now,
            });
        }
        else if (summary.ServiceRefund > 0m)
        {
            _context.Payments.Add(new Payment
            {
                Contract = contract,
                Amount = summary.ServiceRefund,
                PaymentType = PaymentType.REFUND,
                PaymentMethod = normalizedMethod,
                PaymentTime = now,
            });
        }

        // 2. Ghi nhan rieng khoan BOI THUONG HU HAI (neu co)
        if (summary.DamageFee > 0m)
        {
            _context.Payments.Add(new Payment
            {
                Contract = contract,
                Amount = summary.DamageFee,
                PaymentType = PaymentType.DAMAGE,
                PaymentMethod = normalizedMethod,
                PaymentTime = now,
            });
        }

        contract.Status = ContractStatus.COMPLETED;
        await _context.SaveChangesAsync();

        return summary;
    }

    public static ReturnCalculationResult CalculateSettlement(RentalContract contract)
    {
        DateTime returnTime = contract.ActualReturnTime ?? contract.EndTime;
        var (rentalFee, lateFee) = CalculateActualFees(contract, returnTime);
        decimal serviceTotal = rentalFee + lateFee;
        decimal damageFee = contract.DamageFee ?? 0m;
        decimal totalCharge = serviceTotal + damageFee;

        // Can doi rieng phan dich vu voi tien coc
        decimal serviceDue = Math.Max(0m, serviceTotal - contract.DepositAmount);
        decimal serviceRefund = Math.Max(0m, contract.DepositAmount - serviceTotal);

        // Tong can thanh toan / hoan tai quay (sau khi doi tru coc voi ca 2 khoan)
        decimal amountDue = Math.Max(0m, totalCharge - contract.DepositAmount);
        decimal refundAmount = Math.Max(0m, contract.DepositAmount - totalCharge);

        return new ReturnCalculationResult(
            RentalFee: rentalFee,
            LateFee: lateFee,
            ServiceTotal: serviceTotal,
            DamageFee: damageFee,
            TotalCharge: totalCharge,
            DepositAmount: contract.DepositAmount,
            ServiceDue: serviceDue,
            ServiceRefund: serviceRefund,
            AmountDue: amountDue,
            RefundAmount: refundAmount,
            NewVehicleStatus: contract.PostReturnVehicleStatus ?? contract.Vehicle?.Status ?? VehicleStatus.AVAILABLE,
            DamageReason: contract.DamageReason);
    }

    public static (decimal rentalFee, decimal lateFee) CalculateActualFees(RentalContract contract, DateTime actualReturnTime)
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
            .Include(c => c.Request)
            .FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Không tìm thấy hợp đồng với mã: {id}");
    }

    public async Task<List<Payment>> GetPaymentsByContractIdAsync(int contractId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(p => p.ContractId == contractId)
            .OrderBy(p => p.PaymentTime)
            .ThenBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<List<RentalContract>> FindAllAsync(ContractStatus? status = null, int? customerId = null)
    {
        var query = _context.RentalContracts
            .Include(c => c.Customer)
            .Include(c => c.Vehicle)
            .Include(c => c.Staff)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        if (customerId.HasValue)
        {
            query = query.Where(c => c.CustomerId == customerId.Value);
        }

        return await query.OrderByDescending(c => c.Id).ToListAsync();
    }
}
