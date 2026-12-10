using System.ComponentModel.DataAnnotations;

namespace Wooflet.Models;

public class WalkerProfile
{
    [Required]
    public string ApplicationUserId { get; set; } = string.Empty;

    public ApplicationUser ApplicationUser { get; set; } = null!;

    [StringLength(1000)]
    public string? Bio { get; set; }

    [StringLength(500)]
    public string? PhotoPath { get; set; }

    [Range(typeof(decimal), "0.01", "10000")]
    public decimal PricePerWalk { get; set; }

    [Required]
    [StringLength(120)]
    public string Area { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; } = new List<Booking>();
}
