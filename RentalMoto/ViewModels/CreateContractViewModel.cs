using System.ComponentModel.DataAnnotations;
using RentalMoto.Models;

namespace RentalMoto.ViewModels;

public class CreateContractViewModel : IValidatableObject
{
    [Required]
    public int RequestId { get; set; }

    public string? CustomerName { get; set; }
    public string? VehicleLicensePlate { get; set; }
    public RentalType RentalType { get; set; } = RentalType.DAILY;
    public decimal EstimatedTotalFee { get; set; }

    [Required(ErrorMessage = "Số tiền đặt cọc không được để trống")]
    [Range(1000, 9999999000, ErrorMessage = "Số tiền đặt cọc tối thiểu là 1,000 VND")]
    [Display(Name = "Số tiền đặt cọc (VND)")]
    public decimal? DepositAmount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!DepositAmount.HasValue)
        {
            yield break;
        }

        if (DepositAmount.Value % 1000m != 0m)
        {
            yield return new ValidationResult(
                "Số tiền đặt cọc phải là đơn vị hàng nghìn (chia hết cho 1,000 VND, VD: 3,000, 5,000, 55,000)",
                new[] { nameof(DepositAmount) });
        }

        if (EstimatedTotalFee > 0m && DepositAmount.Value > EstimatedTotalFee)
        {
            yield return new ValidationResult(
                $"Số tiền đặt cọc không được vượt quá tiền thuê dự kiến ({EstimatedTotalFee:N0} VND)",
                new[] { nameof(DepositAmount) });
        }
    }
}
