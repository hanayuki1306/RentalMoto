using System.ComponentModel.DataAnnotations;

namespace RentalMoto.ViewModels;

public class CreateCustomerViewModel
{
    [Required(ErrorMessage = "Họ tên không được để trống")]
    [MaxLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Số Căn cước công dân không được để trống")]
    [RegularExpression(@"^([0-9]{9}|[0-9]{12})$", ErrorMessage = "Số CCCD/CMND chỉ gồm chữ số và phải dài đúng 9 hoặc 12 số")]
    [MaxLength(20)]
    [Display(Name = "Căn cước công dân")]
    public string IdCardNo { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    [Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }

    [MaxLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
