using System.ComponentModel.DataAnnotations;
using RentalMoto.Models;
using RentalMoto.Services;

namespace RentalMoto.ViewModels;

public class ConfirmPaymentViewModel : IValidatableObject
{
    [Required]
    public int ContractId { get; set; }

    public RentalContract? Contract { get; set; }
    public ReturnCalculationResult? Settlement { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    [Display(Name = "Phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "CASH";

    [Display(Name = "Xác nhận đã thanh toán")]
    public bool ConfirmPaid { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!ConfirmPaid)
        {
            yield return new ValidationResult(
                "Vui lòng tick xác nhận đã hoàn tất thanh toán với khách hàng",
                new[] { nameof(ConfirmPaid) });
        }
    }
}
