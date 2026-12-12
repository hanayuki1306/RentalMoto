using System.ComponentModel.DataAnnotations;

namespace RentalMoto.ViewModels;

public class ReturnVehicleViewModel
{
    [Required]
    public int ContractId { get; set; }

    public string? CustomerName { get; set; }
    public string? VehicleLicensePlate { get; set; }

    [Required(ErrorMessage = "Thời điểm trả xe thực tế không được để trống")]
    [Display(Name = "Thời điểm trả xe thực tế")]
    [DataType(DataType.DateTime)]
    public DateTime ActualReturnTime { get; set; }

    [Range(0, 9999999999, ErrorMessage = "Phí hư hỏng phải từ 0 đến 9,999,999,999 VND")]
    [Display(Name = "Phí hư hỏng (nếu có, VND)")]
    public decimal? DamageFee { get; set; }

    // Ket qua tinh phi, hien thi sau khi xu ly thanh cong
    public decimal? RentalFee { get; set; }
    public decimal? LateFee { get; set; }
    public decimal? RefundAmount { get; set; }
}
