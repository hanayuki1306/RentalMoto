using System.ComponentModel.DataAnnotations;

namespace RentalMoto.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string IdCardNo { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? DrivingLicenseNo { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }
}
