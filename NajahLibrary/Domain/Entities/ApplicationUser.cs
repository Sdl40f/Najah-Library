using Microsoft.AspNetCore.Identity;

namespace SmartAdmin.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? CIN { get; set; }
    public string? Phone2 { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? AvatarUrl { get; set; }
    public string PreferredLanguage { get; set; } = "ar";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public Client? ClientProfile { get; set; }
    public Employee? EmployeeProfile { get; set; }
    public ICollection<Notification> Notifications { get; set; } = [];
}
