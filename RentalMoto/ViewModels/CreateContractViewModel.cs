using System.ComponentModel.DataAnnotations;

namespace RentalMoto.ViewModels;

public class CreateContractViewModel
{
    [Required]
    public int RequestId { get; set; }

    public string? CustomerName { get; set; }
    public string? VehicleLicensePlate { get; set; }

    [Required(ErrorMessage = "Số tiền cọc không được để trống")]
    [Range(0, double.MaxValue, ErrorMessage = "Số tiền cọc không được âm")]
    [Display(Name = "Số tiền đặt cọc (đ)")]
    public decimal DepositAmount { get; set; }
}
