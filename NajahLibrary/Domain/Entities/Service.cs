namespace SmartAdmin.Domain.Entities;

public class Service
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameFr { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionFr { get; set; }
    public string? RequiredDocumentsAr { get; set; }
    public string? RequiredDocumentsFr { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; }
    public int EstimatedDays { get; set; } = 3;
    public string? IconClass { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool AllowOnlineRequest { get; set; } = true;
    public bool AllowAppointment { get; set; } = true;
    public int SortOrder { get; set; }
    public int TotalRequests { get; set; }
    public double AverageRating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ServiceCategory Category { get; set; } = null!;
    public ICollection<ServiceRequest> Requests { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
