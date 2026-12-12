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

        string defaultPasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");

        if (context.Users.Any())
        {
            if (refreshLegacyDemoAccounts)
            {
                UpdateLegacyDemoAccount(context, "admin", "Đỗ Đức Thắng", "Nguyễn Phi Sơn", "nguyen.phison@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien1", "Lê Văn Phúc", "Trà Hữu Minh", "tra.huuminh@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien2", "Trần Văn Thanh", "Nguyễn Ngọc", "nguyen.ngoc@vietmotorent.example");
                UpdateLegacyDemoAccount(context, "nhanvien3", "Nguyễn Hồng Quân", "Trần Việt Thanh", "tran.vietthanh@vietmotorent.example");
            }

            EnsureTeamRoleAccounts(context, defaultPasswordHash);
            context.SaveChanges();

            return; // Da co du lieu, khong seed lai toan bo
        }

        // ---------------------------------------------------------------
        // 1. Tai khoan nguoi dung
        // ---------------------------------------------------------------
        var admin = new User { Username = "admin", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Phi Sơn", Role = Role.MANAGER, Phone = null, Email = "nguyen.phison@vietmotorent.example", Active = true };
        var staff1 = new User { Username = "nhanvien1", PasswordHash = defaultPasswordHash, FullName = "Trà Hữu Minh", Role = Role.STAFF, Phone = null, Email = "tra.huuminh@vietmotorent.example", Active = true };
        var staff2 = new User { Username = "nhanvien2", PasswordHash = defaultPasswordHash, FullName = "Nguyễn Ngọc", Role = Role.STAFF, Phone = null, Email = "nguyen.ngoc@vietmotorent.example", Active = true };
        var staff3 = new User { Username = "nhanvien3", PasswordHash = defaultPasswordHash, FullName = "Trần Việt Thanh", Role = Role.STAFF, Phone = null, Email = "tran.vietthanh@vietmotorent.example", Active = true };
        var customerUser = new User { Username = "khachhang1", PasswordHash = defaultPasswordHash, FullName = "Đinh Đặng Quốc Trường", Role = Role.CUSTOMER, Phone = "0899806457", Email = "khachhang1@vietmotorent.example", Active = true };

        context.Users.AddRange(admin, staff1, staff2, staff3, customerUser);
        EnsureTeamRoleAccounts(context, defaultPasswordHash);

        // ---------------------------------------------------------------
        // 2. Danh muc phuong tien (65 xe, da dang hang/loai/tinh trang)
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

            // 50 xe du lieu mau bo sung
            new() { LicensePlate = "29C1-101.01", Brand = "Honda", Model = "Wave Alpha 110", Type = "XE_SO", DailyPrice = 120000, HourlyPrice = 20000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-102.02", Brand = "Honda", Model = "Wave RSX FI", Type = "XE_SO", DailyPrice = 130000, HourlyPrice = 22000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-103.03", Brand = "Honda", Model = "Future 125", Type = "XE_SO", DailyPrice = 140000, HourlyPrice = 23000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-104.04", Brand = "Honda", Model = "Vision 2024", Type = "TAY_GA", DailyPrice = 155000, HourlyPrice = 26000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-105.05", Brand = "Honda", Model = "Air Blade 125", Type = "TAY_GA", DailyPrice = 180000, HourlyPrice = 30000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-106.06", Brand = "Honda", Model = "Air Blade 160", Type = "TAY_GA", DailyPrice = 200000, HourlyPrice = 33000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-107.07", Brand = "Honda", Model = "Lead 125", Type = "TAY_GA", DailyPrice = 165000, HourlyPrice = 27000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-108.08", Brand = "Honda", Model = "SH 125i", Type = "TAY_GA", DailyPrice = 300000, HourlyPrice = 50000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29C1-109.09", Brand = "Honda", Model = "SH 160i", Type = "TAY_GA", DailyPrice = 340000, HourlyPrice = 55000, Status = VehicleStatus.RENTED },
            new() { LicensePlate = "29C1-110.10", Brand = "Honda", Model = "Vario 160", Type = "TAY_GA", DailyPrice = 210000, HourlyPrice = 35000, Status = VehicleStatus.AVAILABLE },

            new() { LicensePlate = "29D1-201.11", Brand = "Yamaha", Model = "Sirius FI", Type = "XE_SO", DailyPrice = 120000, HourlyPrice = 20000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-202.12", Brand = "Yamaha", Model = "Jupiter Finn", Type = "XE_SO", DailyPrice = 130000, HourlyPrice = 22000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-203.13", Brand = "Yamaha", Model = "Janus Limited", Type = "TAY_GA", DailyPrice = 155000, HourlyPrice = 26000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-204.14", Brand = "Yamaha", Model = "Grande Hybrid", Type = "TAY_GA", DailyPrice = 190000, HourlyPrice = 32000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-205.15", Brand = "Yamaha", Model = "NVX 155", Type = "TAY_GA", DailyPrice = 210000, HourlyPrice = 35000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-206.16", Brand = "Yamaha", Model = "FreeGo S", Type = "TAY_GA", DailyPrice = 165000, HourlyPrice = 27000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29D1-207.17", Brand = "Yamaha", Model = "Latte", Type = "TAY_GA", DailyPrice = 175000, HourlyPrice = 29000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-208.18", Brand = "Yamaha", Model = "Exciter 155 VVA", Type = "XE_CON_TAY", DailyPrice = 230000, HourlyPrice = 38000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-209.19", Brand = "Yamaha", Model = "MT-15", Type = "XE_CON_TAY", DailyPrice = 280000, HourlyPrice = 45000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29D1-210.20", Brand = "Yamaha", Model = "R15 V4", Type = "XE_CON_TAY", DailyPrice = 320000, HourlyPrice = 52000, Status = VehicleStatus.RENTED },

            new() { LicensePlate = "29E1-301.21", Brand = "Piaggio", Model = "Vespa Primavera", Type = "TAY_GA", DailyPrice = 270000, HourlyPrice = 44000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-302.22", Brand = "Piaggio", Model = "Vespa Sprint S", Type = "TAY_GA", DailyPrice = 290000, HourlyPrice = 47000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-303.23", Brand = "Piaggio", Model = "Liberty 125", Type = "TAY_GA", DailyPrice = 220000, HourlyPrice = 36000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-304.24", Brand = "Piaggio", Model = "Medley 125", Type = "TAY_GA", DailyPrice = 260000, HourlyPrice = 42000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29E1-305.25", Brand = "Suzuki", Model = "Satria F150", Type = "XE_CON_TAY", DailyPrice = 220000, HourlyPrice = 36000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-306.26", Brand = "Suzuki", Model = "GSX-R150", Type = "XE_CON_TAY", DailyPrice = 290000, HourlyPrice = 48000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-307.27", Brand = "Suzuki", Model = "Burgman Street", Type = "TAY_GA", DailyPrice = 190000, HourlyPrice = 32000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-308.28", Brand = "Suzuki", Model = "Impulse 125", Type = "TAY_GA", DailyPrice = 150000, HourlyPrice = 25000, Status = VehicleStatus.INACTIVE },
            new() { LicensePlate = "29E1-309.29", Brand = "SYM", Model = "Attila 50", Type = "TAY_GA", DailyPrice = 110000, HourlyPrice = 18000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29E1-310.30", Brand = "SYM", Model = "Elegant 110", Type = "XE_SO", DailyPrice = 105000, HourlyPrice = 17000, Status = VehicleStatus.AVAILABLE },

            new() { LicensePlate = "29F1-401.31", Brand = "Honda", Model = "Vision Cao Cap", Type = "TAY_GA", DailyPrice = 160000, HourlyPrice = 26000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-402.32", Brand = "Honda", Model = "Vision The Thao", Type = "TAY_GA", DailyPrice = 165000, HourlyPrice = 27000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-403.33", Brand = "Honda", Model = "Wave Alpha Den", Type = "XE_SO", DailyPrice = 120000, HourlyPrice = 20000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-404.34", Brand = "Honda", Model = "Blade 110", Type = "XE_SO", DailyPrice = 115000, HourlyPrice = 19000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-405.35", Brand = "Honda", Model = "SH Mode 2024", Type = "TAY_GA", DailyPrice = 255000, HourlyPrice = 42000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-406.36", Brand = "Honda", Model = "PCX 160", Type = "TAY_GA", DailyPrice = 270000, HourlyPrice = 45000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-407.37", Brand = "Honda", Model = "ADV 160", Type = "TAY_GA", DailyPrice = 290000, HourlyPrice = 48000, Status = VehicleStatus.RENTED },
            new() { LicensePlate = "29F1-408.38", Brand = "Honda", Model = "Winner X ABS", Type = "XE_CON_TAY", DailyPrice = 230000, HourlyPrice = 38000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29F1-409.39", Brand = "Honda", Model = "CBR150R", Type = "XE_CON_TAY", DailyPrice = 310000, HourlyPrice = 50000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29F1-410.40", Brand = "Honda", Model = "Super Cub C125", Type = "XE_SO", DailyPrice = 240000, HourlyPrice = 40000, Status = VehicleStatus.AVAILABLE },

            new() { LicensePlate = "29G1-501.41", Brand = "Yamaha", Model = "Sirius RC", Type = "XE_SO", DailyPrice = 125000, HourlyPrice = 21000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-502.42", Brand = "Yamaha", Model = "Jupiter GP", Type = "XE_SO", DailyPrice = 135000, HourlyPrice = 23000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-503.43", Brand = "Yamaha", Model = "Janus Standard", Type = "TAY_GA", DailyPrice = 150000, HourlyPrice = 25000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-504.44", Brand = "Yamaha", Model = "Grande Standard", Type = "TAY_GA", DailyPrice = 180000, HourlyPrice = 30000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-505.45", Brand = "Yamaha", Model = "PG-1", Type = "XE_SO", DailyPrice = 190000, HourlyPrice = 32000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-506.46", Brand = "Yamaha", Model = "XS155R", Type = "XE_CON_TAY", DailyPrice = 290000, HourlyPrice = 48000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-507.47", Brand = "SYM", Model = "Galaxy 50", Type = "XE_SO", DailyPrice = 100000, HourlyPrice = 17000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-508.48", Brand = "SYM", Model = "Shark 50", Type = "TAY_GA", DailyPrice = 115000, HourlyPrice = 19000, Status = VehicleStatus.MAINTENANCE },
            new() { LicensePlate = "29G1-509.49", Brand = "Piaggio", Model = "Vespa GTS 150", Type = "TAY_GA", DailyPrice = 350000, HourlyPrice = 58000, Status = VehicleStatus.AVAILABLE },
            new() { LicensePlate = "29G1-510.50", Brand = "Honda", Model = "Air Blade 150", Type = "TAY_GA", DailyPrice = 195000, HourlyPrice = 32000, Status = VehicleStatus.INACTIVE },
        };
        context.Vehicles.AddRange(vehicles);

        // ---------------------------------------------------------------
        // 3. Khach hang (88 nguoi tu danh sach)
        // ---------------------------------------------------------------
        var customers = new List<Customer>
        {
            new() { FullName = "Đinh Đặng Quốc Trường", IdCardNo = "074093471774", DrivingLicenseNo = "GPLX-A1-000001", Phone = "0899806457", Address = "Số 461, Quang Trung, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Lê Bảo Long", IdCardNo = "031097722275", DrivingLicenseNo = "GPLX-A1-000002", Phone = "0941345653", Address = "Số 186, Trần Hưng Đạo, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Kim Thị Mỹ Linh", IdCardNo = "040301220457", DrivingLicenseNo = "GPLX-A1-000003", Phone = "0911149042", Address = "Số 39, Nguyễn Thị Minh Khai, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Phan Ngọc Mai", IdCardNo = "068194910452", DrivingLicenseNo = "GPLX-A1-000004", Phone = "0986891482", Address = "Số 477, Võ Văn Ngân, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Mai Lê Như Ngọc", IdCardNo = "074193911408", DrivingLicenseNo = "GPLX-A1-000005", Phone = "0792140584", Address = "Số 77, Lê Hồng Phong, TP. Thủ Đức, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Đặng Thị Quế Trang", IdCardNo = "040188937189", DrivingLicenseNo = "GPLX-A1-000006", Phone = "0847984488", Address = "Số 46, Phan Xích Long, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Duy Anh", IdCardNo = "075092226097", DrivingLicenseNo = "GPLX-A1-000007", Phone = "0904202553", Address = "Số 224, Trần Hưng Đạo, TP. Thủ Đức, TP. Hồ Chí Minh" },
            new() { FullName = "Phan Thị Vĩnh An", IdCardNo = "001305789902", DrivingLicenseNo = "GPLX-A1-000008", Phone = "0381304590", Address = "Số 411, Lê Hồng Phong, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Phúc Nguyên Bảo", IdCardNo = "074201899981", DrivingLicenseNo = "GPLX-A1-000009", Phone = "0325347753", Address = "Số 295, Nguyễn Văn Linh, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Huỳnh Thị Kim Cúc", IdCardNo = "079182201831", DrivingLicenseNo = "GPLX-A1-000010", Phone = "0909292849", Address = "Số 43, Phan Xích Long, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Trương Đức Chính", IdCardNo = "092096869182", DrivingLicenseNo = "GPLX-A1-000011", Phone = "0938132833", Address = "Số 421, Trần Hưng Đạo, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Mạnh Cường", IdCardNo = "036203941473", DrivingLicenseNo = "GPLX-A1-000012", Phone = "0351729508", Address = "Số 138, Quang Trung, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Trúc Đan", IdCardNo = "056205988449", DrivingLicenseNo = "GPLX-A1-000013", Phone = "0705005377", Address = "Số 220, Láng Hạ, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Đào Tấn Đạt", IdCardNo = "036098692265", DrivingLicenseNo = "GPLX-A1-000014", Phone = "0797105237", Address = "Số 317, Điện Biên Phủ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Văn Đạt", IdCardNo = "031096874179", DrivingLicenseNo = "GPLX-A1-000015", Phone = "0339295609", Address = "Số 401, Phan Xích Long, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thanh Điệp", IdCardNo = "001091212060", DrivingLicenseNo = "GPLX-A1-000016", Phone = "0398604178", Address = "Số 436, Cách Mạng Tháng 8, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Phan Thị Hiền Duyên", IdCardNo = "031193342442", DrivingLicenseNo = "GPLX-A1-000017", Phone = "0822550274", Address = "Số 50, Điện Biên Phủ, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Trần Ngọc Giang", IdCardNo = "048089295138", DrivingLicenseNo = "GPLX-A1-000018", Phone = "0986669180", Address = "Số 61, Nguyễn Văn Linh, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Bùi Vân Anh", IdCardNo = "001082763383", DrivingLicenseNo = "GPLX-A1-000019", Phone = "0832755502", Address = "Số 365, Quang Trung, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Đỗ Thị Hằng Ni", IdCardNo = "040191967563", DrivingLicenseNo = "GPLX-A1-000020", Phone = "0939489819", Address = "Số 11, Láng Hạ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Nông Thị Hạnh", IdCardNo = "092195765319", DrivingLicenseNo = "GPLX-A1-000021", Phone = "0948044154", Address = "Số 130, Võ Văn Ngân, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Mỹ Hạnh", IdCardNo = "048305857216", DrivingLicenseNo = "GPLX-A1-000022", Phone = "0843253598", Address = "Số 127, Xuân Thủy, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Trịnh Ngọc Hảo", IdCardNo = "040098730067", DrivingLicenseNo = "GPLX-A1-000023", Phone = "0358515818", Address = "Số 365, Lê Hồng Phong, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Nguyễn Hoàng Hiệp", IdCardNo = "074096994260", DrivingLicenseNo = "GPLX-A1-000024", Phone = "0353081157", Address = "Số 471, Hoàng Văn Thụ, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Anh Hòa", IdCardNo = "077202818334", DrivingLicenseNo = "GPLX-A1-000025", Phone = "0848298438", Address = "Số 130, Láng Hạ, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Đặng Thị Thanh Hương", IdCardNo = "077195877210", DrivingLicenseNo = "GPLX-A1-000026", Phone = "0901945064", Address = "Số 180, Nguyễn Văn Linh, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Mỹ Huyền", IdCardNo = "075302403521", DrivingLicenseNo = "GPLX-A1-000027", Phone = "0377046478", Address = "Số 114, Lê Hồng Phong, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Đặng Duy Khánh", IdCardNo = "077099647547", DrivingLicenseNo = "GPLX-A1-000028", Phone = "0389505054", Address = "Số 231, Nguyễn Văn Linh, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Lắm", IdCardNo = "077191862075", DrivingLicenseNo = "GPLX-A1-000029", Phone = "0985681620", Address = "Số 370, Láng Hạ, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Trần Thái Nghĩa", IdCardNo = "056201369911", DrivingLicenseNo = "GPLX-A1-000030", Phone = "0704386962", Address = "Số 53, Nguyễn Thị Minh Khai, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Cao Diệu Ái", IdCardNo = "040197502693", DrivingLicenseNo = "GPLX-A1-000031", Phone = "0942838828", Address = "Số 96, Phan Xích Long, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Vương Thị Kim Chi", IdCardNo = "036199928136", DrivingLicenseNo = "GPLX-A1-000032", Phone = "0816592781", Address = "Số 74, Trần Hưng Đạo, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Huyền Minh Dương", IdCardNo = "077202555153", DrivingLicenseNo = "GPLX-A1-000033", Phone = "0943686058", Address = "Số 419, Xuân Thủy, TP. Thủ Đức, TP. Hồ Chí Minh" },
            new() { FullName = "Đoàn Thiều Quỳnh Giao", IdCardNo = "079300996097", DrivingLicenseNo = "GPLX-A1-000034", Phone = "0374190575", Address = "Số 61, Quang Trung, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Lê Việt Hoàn", IdCardNo = "074202936681", DrivingLicenseNo = "GPLX-A1-000035", Phone = "0357008473", Address = "Số 120, Quang Trung, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Phan Thị Quyên", IdCardNo = "036198145972", DrivingLicenseNo = "GPLX-A1-000036", Phone = "0903587972", Address = "Số 259, Trần Hưng Đạo, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Văn Lâm", IdCardNo = "079097563635", DrivingLicenseNo = "GPLX-A1-000037", Phone = "0936833393", Address = "Số 335, Điện Biên Phủ, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Chiêu Ái Lê", IdCardNo = "001082354463", DrivingLicenseNo = "GPLX-A1-000038", Phone = "0793249261", Address = "Số 157, Võ Văn Ngân, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Lê Quang Linh", IdCardNo = "001300181183", DrivingLicenseNo = "GPLX-A1-000039", Phone = "0962766531", Address = "Số 352, Điện Biên Phủ, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Ngô Hà Phương Linh", IdCardNo = "075193589469", DrivingLicenseNo = "GPLX-A1-000040", Phone = "0811676862", Address = "Số 198, Láng Hạ, TP. Thủ Đức, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Hồng Loan", IdCardNo = "079191996018", DrivingLicenseNo = "GPLX-A1-000041", Phone = "0702956477", Address = "Số 63, Trần Hưng Đạo, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Ngọc Mỹ", IdCardNo = "048302293770", DrivingLicenseNo = "GPLX-A1-000042", Phone = "0709345621", Address = "Số 296, Xuân Thủy, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thành Nam", IdCardNo = "092094309540", DrivingLicenseNo = "GPLX-A1-000043", Phone = "0883375238", Address = "Số 54, Cách Mạng Tháng 8, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Phan Thị Kim Ngân", IdCardNo = "036303728009", DrivingLicenseNo = "GPLX-A1-000044", Phone = "0389098376", Address = "Số 46, Hoàng Văn Thụ, Quận 10, TP. Hồ Chí Minh" },
            new() { FullName = "Phan Thị Xuân Ngân", IdCardNo = "001190771427", DrivingLicenseNo = "GPLX-A1-000045", Phone = "0855140612", Address = "Số 362, Võ Văn Ngân, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Đào Mỹ Huyền", IdCardNo = "068300500370", DrivingLicenseNo = "GPLX-A1-000046", Phone = "0967777066", Address = "Số 307, Cách Mạng Tháng 8, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Quách Thị Mỹ Huyền", IdCardNo = "079199278769", DrivingLicenseNo = "GPLX-A1-000047", Phone = "0841117887", Address = "Số 98, Điện Biên Phủ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Đỗ Hoàng Phúc", IdCardNo = "077093557744", DrivingLicenseNo = "GPLX-A1-000048", Phone = "0915816079", Address = "Số 68, Cách Mạng Tháng 8, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Đặng Lưu Hồng Phước", IdCardNo = "036089405905", DrivingLicenseNo = "GPLX-A1-000049", Phone = "0833831345", Address = "Số 367, Hoàng Văn Thụ, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Lý Nhựt Thiên", IdCardNo = "036200551623", DrivingLicenseNo = "GPLX-A1-000050", Phone = "0859185118", Address = "Số 276, Lê Hồng Phong, Quận Cầu Giấy, Hà Nội" },
            new() { FullName = "Mạc Tố Nghi", IdCardNo = "048083365977", DrivingLicenseNo = "GPLX-A1-000051", Phone = "0822695640", Address = "Số 65, Điện Biên Phủ, Quận Cầu Giấy, Hà Nội" },
            new() { FullName = "Trịnh Khánh Ngọc", IdCardNo = "040304514704", DrivingLicenseNo = "GPLX-A1-000052", Phone = "0354138954", Address = "Số 318, Hoàng Văn Thụ, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Đàm Thảo Nhi", IdCardNo = "001301961848", DrivingLicenseNo = "GPLX-A1-000053", Phone = "0945640898", Address = "Số 60, Láng Hạ, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Tạ Huỳnh Như", IdCardNo = "048195615216", DrivingLicenseNo = "GPLX-A1-000054", Phone = "0396219070", Address = "Số 457, Võ Văn Ngân, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Mỹ Nương", IdCardNo = "092300568397", DrivingLicenseNo = "GPLX-A1-000055", Phone = "0907320425", Address = "Số 359, Võ Văn Ngân, Quận 10, TP. Hồ Chí Minh" },
            new() { FullName = "Đỗ Quang Sang", IdCardNo = "075099384120", DrivingLicenseNo = "GPLX-A1-000056", Phone = "0906810521", Address = "Số 113, Láng Hạ, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Lê Hoàng Thi", IdCardNo = "056200141346", DrivingLicenseNo = "GPLX-A1-000057", Phone = "0968275809", Address = "Số 92, Nguyễn Văn Linh, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Phúc Thịnh", IdCardNo = "079205710111", DrivingLicenseNo = "GPLX-A1-000058", Phone = "0374534146", Address = "Số 75, Láng Hạ, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Lưu Bảo Quốc", IdCardNo = "075094464256", DrivingLicenseNo = "GPLX-A1-000059", Phone = "0364239111", Address = "Số 340, Trần Hưng Đạo, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Đỗ Ngọc Hải", IdCardNo = "079093920571", DrivingLicenseNo = "GPLX-A1-000060", Phone = "0903526494", Address = "Số 304, Lê Hồng Phong, Quận 5, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Mai Hoàng Vũ", IdCardNo = "001095303743", DrivingLicenseNo = "GPLX-A1-000061", Phone = "0331143747", Address = "Số 235, Trần Hưng Đạo, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Lê Nha Trang", IdCardNo = "074198548660", DrivingLicenseNo = "GPLX-A1-000062", Phone = "0349544495", Address = "Số 216, Võ Văn Ngân, Quận Đống Đa, Hà Nội" },
            new() { FullName = "Nguyễn Thị Vân", IdCardNo = "040301549674", DrivingLicenseNo = "GPLX-A1-000063", Phone = "0393831540", Address = "Số 76, Hoàng Văn Thụ, Quận 10, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Mỹ Trân", IdCardNo = "068199833161", DrivingLicenseNo = "GPLX-A1-000064", Phone = "0384807237", Address = "Số 41, Võ Văn Ngân, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Vũ Minh Triệu", IdCardNo = "079089569273", DrivingLicenseNo = "GPLX-A1-000065", Phone = "0849775404", Address = "Số 107, Võ Văn Ngân, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thụy Hoàng Trinh", IdCardNo = "001197535170", DrivingLicenseNo = "GPLX-A1-000066", Phone = "0897853253", Address = "Số 111, Láng Hạ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Hoà Thị Xuyên", IdCardNo = "056301510260", DrivingLicenseNo = "GPLX-A1-000067", Phone = "0845759630", Address = "Số 254, Lê Hồng Phong, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Đoàn Thị Hồng Vân", IdCardNo = "031198333087", DrivingLicenseNo = "GPLX-A1-000068", Phone = "0989697488", Address = "Số 403, Điện Biên Phủ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Đặng Chí Luận", IdCardNo = "075087520165", DrivingLicenseNo = "GPLX-A1-000069", Phone = "0917866819", Address = "Số 207, Trần Hưng Đạo, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Thái Phúc Toàn", IdCardNo = "079082906498", DrivingLicenseNo = "GPLX-A1-000070", Phone = "0841232463", Address = "Số 243, Trần Hưng Đạo, Quận Cầu Giấy, Hà Nội" },
            new() { FullName = "Nguyễn Phi Sơn", IdCardNo = "079095274547", DrivingLicenseNo = "GPLX-A1-000071", Phone = "0931950436", Address = "Số 285, Xuân Thủy, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Hoàng Đại Thanh", IdCardNo = "056094548305", DrivingLicenseNo = "GPLX-A1-000072", Phone = "0896223456", Address = "Số 187, Nguyễn Văn Linh, Quận 10, TP. Hồ Chí Minh" },
            new() { FullName = "Trần Việt Thanh", IdCardNo = "077079974527", DrivingLicenseNo = "GPLX-A1-000073", Phone = "0342973076", Address = "Số 420, Quang Trung, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Mạnh Tiến", IdCardNo = "056095489363", DrivingLicenseNo = "GPLX-A1-000074", Phone = "0969301773", Address = "Số 63, Láng Hạ, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thị Kiều Tiên", IdCardNo = "036300370936", DrivingLicenseNo = "GPLX-A1-000075", Phone = "0832721695", Address = "Số 420, Phan Xích Long, Quận Tân Bình, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Thuỳ Trang", IdCardNo = "077193209688", DrivingLicenseNo = "GPLX-A1-000076", Phone = "0901883024", Address = "Số 411, Phan Xích Long, Quận 10, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Hoàng Lê Công", IdCardNo = "077098903683", DrivingLicenseNo = "GPLX-A1-000077", Phone = "0915572500", Address = "Số 311, Cách Mạng Tháng 8, TP. Thủ Đức, TP. Hồ Chí Minh" },
            new() { FullName = "Trà Hữu Minh", IdCardNo = "056201200179", DrivingLicenseNo = "GPLX-A1-000078", Phone = "0331980582", Address = "Số 357, Nguyễn Thị Minh Khai, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Trình Dì Phùng", IdCardNo = "074095382966", DrivingLicenseNo = "GPLX-A1-000079", Phone = "0859543930", Address = "Số 334, Nguyễn Văn Linh, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Ông Tấn Phát", IdCardNo = "077082175423", DrivingLicenseNo = "GPLX-A1-000080", Phone = "0826721848", Address = "Số 238, Hoàng Văn Thụ, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Tấn Dăng", IdCardNo = "074087372264", DrivingLicenseNo = "GPLX-A1-000081", Phone = "0387172522", Address = "Số 161, Điện Biên Phủ, Quận 7, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Ngọc Thắng", IdCardNo = "068090948114", DrivingLicenseNo = "GPLX-A1-000082", Phone = "0353572625", Address = "Số 212, Nguyễn Văn Linh, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Văn Đức", IdCardNo = "074097465992", DrivingLicenseNo = "GPLX-A1-000083", Phone = "0335844903", Address = "Số 155, Xuân Thủy, Quận 1, TP. Hồ Chí Minh" },
            new() { FullName = "Vũ Đức Hoàn", IdCardNo = "075095656173", DrivingLicenseNo = "GPLX-A1-000084", Phone = "0336773704", Address = "Số 431, Láng Hạ, Quận Phú Nhuận, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Khắc Huy", IdCardNo = "074200760722", DrivingLicenseNo = "GPLX-A1-000085", Phone = "0852852494", Address = "Số 372, Võ Văn Ngân, Quận Bình Thạnh, TP. Hồ Chí Minh" },
            new() { FullName = "Phạm Thị Linh", IdCardNo = "074185139234", DrivingLicenseNo = "GPLX-A1-000086", Phone = "0828734182", Address = "Số 29, Quang Trung, Quận 3, TP. Hồ Chí Minh" },
            new() { FullName = "Kiều Tuấn Minh", IdCardNo = "040091510696", DrivingLicenseNo = "GPLX-A1-000087", Phone = "0983087548", Address = "Số 39, Lê Hồng Phong, Quận Gò Vấp, TP. Hồ Chí Minh" },
            new() { FullName = "Nguyễn Ngọc", IdCardNo = "056194876177", DrivingLicenseNo = "GPLX-A1-000088", Phone = "0915515323", Address = "Số 231, Hoàng Văn Thụ, Quận 1, TP. Hồ Chí Minh" },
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

    private static void EnsureTeamRoleAccounts(ApplicationDbContext context, string passwordHash)
    {
        var members = new (string Prefix, string FullName, string EmailPrefix)[]
        {
            ("son", "Nguyễn Phi Sơn", "nguyen.phison"),
            ("thanh", "Trần Việt Thanh", "tran.vietthanh"),
            ("minh", "Trà Hữu Minh", "tra.huuminh"),
            ("ngoc", "Nguyễn Ngọc", "nguyen.ngoc"),
        };

        var roleDefs = new (string Suffix, Role Role)[]
        {
            ("admin", Role.MANAGER),
            ("nhanvien", Role.STAFF),
            ("khach", Role.CUSTOMER),
        };

        var existingUsernames = context.Users
            .Select(u => u.Username)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (prefix, fullName, emailPrefix) in members)
        {
            foreach (var (suffix, role) in roleDefs)
            {
                string username = $"{prefix}_{suffix}";
                if (existingUsernames.Contains(username))
                {
                    continue;
                }

                context.Users.Add(new User
                {
                    Username = username,
                    PasswordHash = passwordHash,
                    FullName = fullName,
                    Role = role,
                    Phone = null,
                    Email = $"{emailPrefix}.{suffix}@vietmotorent.example",
                    Active = true,
                });
                existingUsernames.Add(username);
            }
        }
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
