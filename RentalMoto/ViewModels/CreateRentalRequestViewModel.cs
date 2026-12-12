using System.ComponentModel.DataAnnotations;
using RentalMoto.Models;

namespace RentalMoto.ViewModels;

public class CreateRentalRequestViewModel
{
    [Required(ErrorMessage = "Vui lòng tìm và chọn khách hàng (hoặc tạo khách hàng mới)")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khách hàng hợp lệ")]
    [Display(Name = "Khách hàng")]
    public int? CustomerId { get; set; }

    public string? SelectedCustomerName { get; set; }
    public string? SelectedCustomerIdCard { get; set; }
    public string? SelectedCustomerPhone { get; set; }

    [Required]
    public int VehicleId { get; set; }

    public string? VehicleLicensePlate { get; set; }
    public string? VehicleDisplayName { get; set; }
    public decimal DailyPrice { get; set; }
    public decimal HourlyPrice { get; set; }

    [Required]
    [Display(Name = "Hình thức thuê")]
    public RentalType RentalType { get; set; } = RentalType.DAILY;

    [Required(ErrorMessage = "Thời điểm nhận xe không được để trống")]
    [Display(Name = "Thời điểm nhận xe")]
    [DataType(DataType.DateTime)]
    public DateTime RequestedStart { get; set; }

    [Required(ErrorMessage = "Thời điểm trả xe dự kiến không được để trống")]
    [Display(Name = "Thời điểm trả xe dự kiến")]
    [DataType(DataType.DateTime)]
    public DateTime RequestedEnd { get; set; }
}
