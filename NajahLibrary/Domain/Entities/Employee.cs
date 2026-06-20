namespace SmartAdmin.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Department { get; set; }
    public bool IsAvailable { get; set; } = true;
    public DateTime HiredAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ICollection<ServiceRequest> AssignedRequests { get; set; } = [];
    public ICollection<Appointment> ManagedAppointments { get; set; } = [];
}
