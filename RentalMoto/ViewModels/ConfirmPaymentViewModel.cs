using System.ComponentModel.DataAnnotations;
using RentalMoto.Models;
using RentalMoto.Services;

namespace RentalMoto.ViewModels;

public class ConfirmPaymentViewModel
{
    [Required]
    public int ContractId { get; set; }

    public RentalContract? Contract { get; set; }
    public ReturnCalculationResult? Settlement { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    [Display(Name = "Phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "CASH";

    [Range(typeof(bool), "true", "true", ErrorMessage = "Vui lòng tick xác nhận đã hoàn tất thanh toán với khách hàng")]
    [Display(Name = "Xác nhận đã thanh toán")]
    public bool ConfirmPaid { get; set; }
}
