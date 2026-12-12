using System.ComponentModel.DataAnnotations;

namespace RentalMoto.ViewModels;

public class CreateRentalRequestViewModel
{
    [Required(ErrorMessage = "Mã khách hàng không được để trống")]
    [Display(Name = "Mã khách hàng")]
    public int CustomerId { get; set; }

    [Required]
    public int VehicleId { get; set; }

    public string? VehicleLicensePlate { get; set; }

    [Required(ErrorMessage = "Thời điểm nhận xe không được để trống")]
    [Display(Name = "Thời điểm nhận xe")]
    [DataType(DataType.DateTime)]
    public DateTime RequestedStart { get; set; }

    [Required(ErrorMessage = "Thời điểm trả xe dự kiến không được để trống")]
    [Display(Name = "Thời điểm trả xe dự kiến")]
    [DataType(DataType.DateTime)]
    public DateTime RequestedEnd { get; set; }
}
