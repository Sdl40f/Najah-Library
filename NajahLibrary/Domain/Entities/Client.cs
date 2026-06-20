namespace SmartAdmin.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? Profession { get; set; }
    public string? Notes { get; set; }
    public int TotalRequests { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<ServiceRequest> Requests { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
