using Microsoft.EntityFrameworkCore;
using RentalMoto.Models;

namespace RentalMoto.Data;

/// <summary>
/// Sinh du lieu mau (mock) de demo khi chay ung dung lan dau.
/// Mat khau goc cho tat ca tai khoan mau: "123456".
/// </summary>
public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context, bool refreshLegacyDemoAccounts = false)
    {
        context.Database.Migrate();

        if (context.Users.Any())
        {
            if (refreshLegacyDemoAccounts)
            {
                UpdateLegacyDemoAccount(context, "admin", "Đỗ Đức Thắng", "Nguyễn Phi Sơn", "nguyen.phison@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien1", "Lê Văn Phúc", "Trà Hữu Minh", "tra.huuminh@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien2", "Trần Văn Thanh", "Nguyễn Ngọc", "nguyen.ngoc@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien3", "Nguyễn Hồng Quân", "Trần Việt Thanh", "tran.vietthanh@vietmotorent.example");
                context.SaveChanges();
            }

            return; // Da co du lieu, khong seed lai
        }

        string defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

        // ---------------------------------------------------------------
        // 1. Tai khoan nguoi dung
        // ---------------------------------------------------------------
        var admin = new User { Username = "admin", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Phi Sơn", Role = Role.MANAGER, Phone = null, Email = "nguyen.phison@vietmotorent.example", Active = true };
        var staff1 = new User { Username = "nhanvien1", PasswordHash = defaultPasswordHash, FullName = "Trà Hữu Minh", Role = Role.STAFF, Phone = null, Email = "tra.huuminh@vietmotorent.example", Active = true };
        var staff2 = new User { Username = "nhanvien2", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Ngọc", Role = Role.STAFF, Phone = null, Email = "nguyen.ngoc@vietmotorent.example", Active = true };
        var staff3 = new User { Username = "nhanvien3", PasswordHash = defaultPasswordHash, FullName = "Trần Việt Thanh", Role = Role.STAFF, Phone = null, Email = "tran.vietthanh@vietmotorent.example", Active = true };
        var customerUser = new User { Username = "khachhang1", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Văn A", Role = Role.CUSTOMER, Phone = "0000000000", Email = "khachhang1@vietmotorent.example", Active = true };

        context.Users.AddRange(admin, staff1, staff2, staff3, customerUser);

        // ---------------------------------------------------------------
        // 2. Danh muc phuong tien (15 xe, da dang hang/loai/tinh trang)
        // ---------------------------------------------------------------
        var vehicles = new List<Vehicle>
        {
            new() { LicensePlate = "29A1-123.45", Brand = "Honda", Model = "Wave Alpha", Type = "XE_SO", DailyPrice = 120000, HourlyPrice = 20000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29A1-234.56", Brand = "Honda", Model = "Vision", Type = "TAY_GA", DailyPrice = 150000, HourlyPrice = 25000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29A1-345.67", Brand = "Yamaha", Model = "Sirius", Type = "XE_SO", DailyPrice = 120000, HourlyPrice = 20000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29A1-456.78", Brand = "Yamaha", Model = "Janus", Type = "TAY_GA", DailyPrice = 150000, HourlyPrice = 25000, Status = VehicleStatus.RENTED },
            new() { LicensePlate = "29A1-567.89", Brand = "Honda", Model = "Air Blade", Type = "TAY_GA", DailyPrice = 180000, HourlyPrice = 30000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29A1-678.90", Brand = "Honda", Model = "Wave RSX", Type = "XE_SO", DailyPrice = 130000, HourlyPrice = 22000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29B2-111.22", Brand = "Yamaha", Model = "Exciter 155", Type = "XE_CON_TAY", DailyPrice = 220000, HourlyPrice = 35000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-222.33", Brand = "Honda", Model = "Winner X", Type = "XE_CON_TAY", DailyPrice = 220000, HourlyPrice = 35000, Status = VehicleStatus.RENTED },
            new() { LicensePlate = "29B2-333.44", Brand = "Piaggio", Model = "Vespa Sprint", Type = "TAY_GA", DailyPrice = 280000, HourlyPrice = 45000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-444.55", Brand = "Honda", Model = "SH Mode", Type = "TAY_GA", DailyPrice = 250000, HourlyPrice = 40000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-555.66", Brand = "Yamaha", Model = "Grande", Type = "TAY_GA", DailyPrice = 180000, HourlyPrice = 30000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-666.77", Brand = "Suzuki", Model = "Raider R150", Type = "XE_CON_TAY", DailyPrice = 210000, HourlyPrice = 35000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29B2-777.88", Brand = "Honda", Model = "Lead", Type = "TAY_GA", DailyPrice = 160000, HourlyPrice = 26000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-888.99", Brand = "Yamaha", Model = "Jupiter", Type = "XE_SO", DailyPrice = 110000, HourlyPrice = 18000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29B2-999.00", Brand = "Honda", Model = "Blade", Type = "XE_SO", DailyPrice = 115000, HourlyPrice = 19000, Status = VehicleStatus.INACTIVE },
        };
        context.Vehicles.AddRange(vehicles);

        // ---------------------------------------------------------------
        // 3. Khach hang (8 nguoi)
        // ---------------------------------------------------------------
        var customers = new List<Customer>
        {
            new() { FullName = "Nguyễn Văn A", IdCardNo = "001096012345", DrivingLicenseNo = "GPLX-A2-001234", Phone = "0000000000", Address = "Số 10, Ngõ 5, Cầu Giấy, Hà Nội" },
            new() { FullName = "Trần Thị B", IdCardNo = "001097023456", DrivingLicenseNo = "GPLX-A1-002345", Phone = "0000000000", Address = "Số 22, Trần Duy Hưng, Hà Nội" },
            new() { FullName = "Phạm Văn C", IdCardNo = "001098034567", DrivingLicenseNo = "GPLX-A2-003456", Phone = "0000000000", Address = "Số 8, Xuân Thủy, Cầu Giấy, Hà Nội" },
            new() { FullName = "Lê Thị D", IdCardNo = "001099045678", DrivingLicenseNo = "GPLX-A1-004567", Phone = "0000000000", Address = "Số 45, Nguyễn Trãi, Thanh Xuân, Hà Nội" },
            new() { FullName = "Hoàng Văn E", IdCardNo = "001093056789", DrivingLicenseNo = "GPLX-A2-005678", Phone = "0000000000", Address = "Số 12, Kim Mã, Ba Đình, Hà Nội" },
            new() { FullName = "Vũ Thị F", IdCardNo = "001094067890", DrivingLicenseNo = "GPLX-A1-006789", Phone = "0000000000", Address = "Số 67, Láng Hạ, Đống Đa, Hà Nội" },
            new() { FullName = "Đặng Văn G", IdCardNo = "001095078901", DrivingLicenseNo = "GPLX-A2-007890", Phone = "0000000000", Address = "Số 90, Giải Phóng, Hai Bà Trưng, Hà Nội" },
            new() { FullName = "Bùi Thị H", IdCardNo = "001092089012", DrivingLicenseNo = "GPLX-A1-008901", Phone = "0000000000", Address = "Số 3, Hoàng Quốc Việt, Cầu Giấy, Hà Nội" },
        };
        context.Customers.AddRange(customers);

        context.SaveChanges(); // luu truoc de co Id cho cac thuc the tren

        // ---------------------------------------------------------------
        // 4. Yeu cau dat thue mau (dang cho xac nhan - PENDING)
        // ---------------------------------------------------------------
        var now = DateTime.Now;
        var pendingRequest1 = new RentalRequest
        {
            CustomerId = customers[3].Id, // Le Thi D
            VehicleId = vehicles[0].Id,   // Wave Alpha (AVAILABLE)
            RequestedStart = now.AddDays(1),
            RequestedEnd = now.AddDays(3),
            Status = RequestStatus.PENDING,
            CreatedAt = now.AddHours(-2),
        };
        var pendingRequest2 = new RentalRequest
        {
            CustomerId = customers[4].Id, // Hoang Van E
            VehicleId = vehicles[6].Id,   // Exciter 155 (AVAILABLE)
            RequestedStart = now.AddDays(2),
            RequestedEnd = now.AddDays(2).AddHours(6),
            Status = RequestStatus.PENDING,
            CreatedAt = now.AddHours(-5),
        };
        context.RentalRequests.AddRange(pendingRequest1, pendingRequest2);
        context.SaveChanges();

        // ---------------------------------------------------------------
        // 5. Hop dong dang hoat dong (ACTIVE) - tuong ung xe da RENTED o tren
        // ---------------------------------------------------------------
        var activeSourceRequest = new RentalRequest
        {
            CustomerId = customers[0].Id, // Nguyen Van A
            VehicleId = vehicles[3].Id,   // Janus (RENTED)
            RequestedStart = now.AddDays(-1),
            RequestedEnd = now.AddDays(1),
            Status = RequestStatus.CONFIRMED,
            CreatedAt = now.AddDays(-1).AddHours(-1),
        };
        context.RentalRequests.Add(activeSourceRequest);
        context.SaveChanges();

        var activeContract = new RentalContract
        {
            RequestId = activeSourceRequest.Id,
            CustomerId = customers[0].Id,
            VehicleId = vehicles[3].Id,
            StaffId = staff1.Id,
            StartTime = now.AddDays(-1),
            EndTime = now.AddDays(1),
            DepositAmount = 300000,
            Status = ContractStatus.ACTIVE,
        };
        context.RentalContracts.Add(activeContract);
        context.SaveChanges();
        context.Payments.Add(new Payment { ContractId = activeContract.Id, Amount = 300000, PaymentMethod = "CASH", PaymentTime = now.AddDays(-1), PaymentType = PaymentType.DEPOSIT });

        var activeSourceRequest2 = new RentalRequest
        {
            CustomerId = customers[5].Id, // Vu Thi F
            VehicleId = vehicles[7].Id,   // Winner X (RENTED)
            RequestedStart = now.AddHours(-6),
            RequestedEnd = now.AddDays(2).AddHours(-6),
            Status = RequestStatus.CONFIRMED,
            CreatedAt = now.AddHours(-7),
        };
        context.RentalRequests.Add(activeSourceRequest2);
        context.SaveChanges();

        var activeContract2 = new RentalContract
        {
            RequestId = activeSourceRequest2.Id,
            CustomerId = customers[5].Id,
            VehicleId = vehicles[7].Id,
            StaffId = staff3.Id,
            StartTime = now.AddHours(-6),
            EndTime = now.AddDays(2).AddHours(-6),
            DepositAmount = 400000,
            Status = ContractStatus.ACTIVE,
        };
        context.RentalContracts.Add(activeContract2);
        context.SaveChanges();
        context.Payments.Add(new Payment { ContractId = activeContract2.Id, Amount = 400000, PaymentMethod = "CASH", PaymentTime = now.AddHours(-6), PaymentType = PaymentType.DEPOSIT });

        // ---------------------------------------------------------------
        // 6. Hop dong da hoan tat (COMPLETED) - minh hoa lich su giao dich
        // ---------------------------------------------------------------
        var completedSourceRequest = new RentalRequest
        {
            CustomerId = customers[1].Id, // Tran Thi B
            VehicleId = vehicles[1].Id,   // Vision
            RequestedStart = now.AddDays(-5),
            RequestedEnd = now.AddDays(-3),
            Status = RequestStatus.CONFIRMED,
            CreatedAt = now.AddDays(-5).AddHours(-1),
        };
        context.RentalRequests.Add(completedSourceRequest);
        context.SaveChanges();

        var completedContract = new RentalContract
        {
            RequestId = completedSourceRequest.Id,
            CustomerId = customers[1].Id,
            VehicleId = vehicles[1].Id,
            StaffId = staff2.Id,
            StartTime = now.AddDays(-5),
            EndTime = now.AddDays(-3),
            ActualReturnTime = now.AddDays(-3).AddHours(1), // tra tre 1 gio
            DepositAmount = 300000,
            DamageFee = null,
            Status = ContractStatus.COMPLETED,
        };
        context.RentalContracts.Add(completedContract);
        context.SaveChanges();
        context.Payments.AddRange(
            new Payment { ContractId = completedContract.Id, Amount = 300000, PaymentMethod = "CASH", PaymentTime = now.AddDays(-5), PaymentType = PaymentType.DEPOSIT },
            new Payment { ContractId = completedContract.Id, Amount = 260000, PaymentMethod = "CASH", PaymentTime = now.AddDays(-3).AddHours(1), PaymentType = PaymentType.REFUND }
        );
        context.Feedbacks.Add(new Feedback { ContractId = completedContract.Id, Rating = 5, Comment = "Xe sạch sẽ, nhân viên nhiệt tình, thủ tục nhanh gọn.", CreatedAt = now.AddDays(-3).AddHours(2) });

        context.SaveChanges();
    }

    private static void UpdateLegacyDemoAccount(
        ApplicationDbContext context,
        string username,
        string legacyFullName,
        string fullName,
        string email)
    {
        var user = context.Users.SingleOrDefault(u =>
            u.Username == username && u.FullName == legacyFullName);
        if (user == null)
        {
            return;
        }

        user.FullName = fullName;
        user.Phone = null;
        user.Email = email;
    }
}
