namespace RentalMoto.Models;

public static class EnumExtensions
{
    public static string ToVietnamese(this VehicleStatus status) => status switch
    {
        VehicleStatus.AVAILABLE => "Sẵn sàng",
        VehicleStatus.RENTED => "Đang thuê",
        VehicleStatus.MAINTENANCE => "Bảo trì",
        VehicleStatus.INACTIVE => "Ngừng hoạt động",
        _ => status.ToString(),
    };

    public static string ToVietnamese(this RequestStatus status) => status switch
    {
        RequestStatus.PENDING => "Chờ xác nhận",
        RequestStatus.CONFIRMED => "Đã xác nhận",
        RequestStatus.REJECTED => "Từ chối",
        RequestStatus.CANCELLED => "Đã hủy",
        _ => status.ToString(),
    };

    public static string ToVietnamese(this ContractStatus status) => status switch
    {
        ContractStatus.ACTIVE => "Đang hoạt động",
        ContractStatus.PENDING_PAYMENT => "Chờ thanh toán",
        ContractStatus.COMPLETED => "Hoàn tất",
        ContractStatus.DISPUTED => "Tranh chấp",
        _ => status.ToString(),
    };

    public static string ToVietnamese(this RentalType rentalType) => rentalType switch
    {
        RentalType.HOURLY => "Theo giờ",
        _ => "Theo ngày",
    };

    public static string ToVietnamese(this PaymentType paymentType) => paymentType switch
    {
        PaymentType.DEPOSIT => "Tiền đặt cọc",
        PaymentType.FINAL => "Thanh toán dịch vụ thuê",
        PaymentType.REFUND => "Hoàn tiền cọc",
        PaymentType.DAMAGE => "Bồi thường hư hại",
        _ => paymentType.ToString(),
    };

    public static string PaymentMethodToVietnamese(string? method) => method?.ToUpperInvariant() switch
    {
        "CASH" => "Tiền mặt",
        "TRANSFER" or "BANK_TRANSFER" => "Chuyển khoản",
        _ => method ?? "Khác",
    };

    public static string VehicleTypeToVietnamese(string? type) => type?.ToUpperInvariant() switch
    {
        "TAY_GA" => "Xe tay ga",
        "XE_SO" => "Xe số",
        "XE_CON_TAY" => "Xe côn tay",
        _ => type ?? "Khác",
    };

    public static string RoleToVietnamese(string? role) => role?.ToUpperInvariant() switch
    {
        "MANAGER" => "Quản lý",
        "STAFF" => "Nhân viên",
        "CUSTOMER" => "Khách hàng",
        _ => role ?? string.Empty,
    };
}
