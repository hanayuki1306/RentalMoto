using System.ComponentModel.DataAnnotations;

namespace RentalMoto.Models;

public class RentalRequest
{
    public int Id { get; set; }

    [Required]
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required]
    public int VehicleId { get; set; }
    public Vehicle? Vehicle { get; set; }

    [Required]
    public DateTime RequestedStart { get; set; }

    [Required]
    public DateTime RequestedEnd { get; set; }

    [Required]
    public RentalType RentalType { get; set; } = RentalType.DAILY;

    [Required]
    public RequestStatus Status { get; set; } = RequestStatus.PENDING;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
