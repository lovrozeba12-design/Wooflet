using System.ComponentModel.DataAnnotations;

namespace Wooflet.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;

    [Required]
    public string WalkerProfileId { get; set; } = string.Empty;

    public WalkerProfile WalkerProfile { get; set; } = null!;

    [Required]
    public int DogId { get; set; }

    public Dog Dog { get; set; } = null!;

    public BookingService Service { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public ICollection<ChatMessage> ChatMessages { get; } = new List<ChatMessage>();
}
