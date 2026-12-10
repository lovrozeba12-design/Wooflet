using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Wooflet.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FullName { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    public WalkerProfile? WalkerProfile { get; set; }

    public ICollection<Dog> Dogs { get; } = new List<Dog>();

    public ICollection<Booking> OwnerBookings { get; } = new List<Booking>();

    public ICollection<ChatMessage> SentChatMessages { get; } = new List<ChatMessage>();
}
