using System.ComponentModel.DataAnnotations;

namespace Wooflet.Models;

public class Dog
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Breed { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;

    public ICollection<Booking> Bookings { get; } = new List<Booking>();
}
