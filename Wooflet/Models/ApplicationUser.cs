using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Wooflet.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FullName { get; set; }

    [StringLength(100)]
    public string? City { get; set; }
}
