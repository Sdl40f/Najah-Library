namespace SmartAdmin.Domain.Entities;

public class Review
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int ClientId { get; set; }
    public int? RequestId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public bool IsPublished { get; set; } = true;
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Service Service { get; set; } = null!;
    public Client Client { get; set; } = null!;
    public ServiceRequest? Request { get; set; }
}
