using System.ComponentModel.DataAnnotations;

namespace RentalMoto.Models;

public class Feedback
{
    public int Id { get; set; }

    [Required]
    public int ContractId { get; set; }
    public RentalContract? Contract { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
