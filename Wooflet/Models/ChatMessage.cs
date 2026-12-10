using System.ComponentModel.DataAnnotations;

namespace Wooflet.Models;

public class ChatMessage
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    [Required]
    public string SenderId { get; set; } = string.Empty;

    public ApplicationUser Sender { get; set; } = null!;

    [Required]
    [StringLength(2000)]
    public string Body { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? ReadAtUtc { get; set; }
}
