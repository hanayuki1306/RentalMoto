using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalMoto.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Model { get; set; }

    [MaxLength(30)]
    public string? Type { get; set; }

    [Required, Column(TypeName = "decimal(12,2)")]
    public decimal DailyPrice { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? HourlyPrice { get; set; }

    [Required]
    public VehicleStatus Status { get; set; } = VehicleStatus.AVAILABLE;

    [MaxLength(500)]
    public string? StatusNote { get; set; }
}
