using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalMoto.Models;

public class RentalContract
{
    public int Id { get; set; }

    [Required]
    public int RequestId { get; set; }
    public RentalRequest? Request { get; set; }

    [Required]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required]
    public int StaffId { get; set; }
    public User? Staff { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    public DateTime? ActualReturnTime { get; set; }

    [Required, Column(TypeName = "decimal(12,2)")]
    public decimal DepositAmount { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? DamageFee { get; set; }

    [MaxLength(500)]
    public string? DamageReason { get; set; }

    public VehicleStatus? PostReturnVehicleStatus { get; set; }

    [Required]
    public RentalType RentalType { get; set; } = RentalType.DAILY;

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.ACTIVE;
}
