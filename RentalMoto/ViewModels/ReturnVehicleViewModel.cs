using System.ComponentModel.DataAnnotations;
using RentalMoto.Models;

namespace RentalMoto.ViewModels;

public class ReturnVehicleViewModel : IValidatableObject
{
    [Required]
    public int ContractId { get; set; }

    public string? CustomerName { get; set; }
    public string? VehicleLicensePlate { get; set; }
    public RentalType RentalType { get; set; } = RentalType.DAILY;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal DepositAmount { get; set; }

    [Required(ErrorMessage = "Thời điểm trả xe thực tế không được để trống")]
    [Display(Name = "Thời điểm trả xe thực tế")]
    [DataType(DataType.DateTime)]
    public DateTime ActualReturnTime { get; set; }

    [Range(0, 9999999000, ErrorMessage = "Phí hư hỏng phải từ 0 đến 9,999,999,000 VND")]
    [Display(Name = "Phí hư hỏng (nếu có, VND)")]
    public decimal? DamageFee { get; set; }

    // Ket qua quyet toan, hien thi sau khi xu ly thanh cong
    public decimal? RentalFee { get; set; }
    public decimal? LateFee { get; set; }
    public decimal? TotalCharge { get; set; }
    public decimal? AmountDue { get; set; }
    public decimal? RefundAmount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DamageFee.HasValue && DamageFee.Value > 0m && DamageFee.Value % 1000m != 0m)
        {
            yield return new ValidationResult(
                "Phí hư hỏng phải là đơn vị hàng nghìn (chia hết cho 1,000 VND)",
                new[] { nameof(DamageFee) });
        }
    }
}
