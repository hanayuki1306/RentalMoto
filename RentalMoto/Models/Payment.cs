using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalMoto.Models;

public class Payment
{
    public int Id { get; set; }

    [Required]
    public int ContractId { get; set; }
    public RentalContract? Contract { get; set; }

    [Required, Column(TypeName = "decimal(12,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(30)]
    public string PaymentMethod { get; set; } = "CASH";

    public DateTime PaymentTime { get; set; } = DateTime.Now;

    [Required]
    public PaymentType PaymentType { get; set; }
}
