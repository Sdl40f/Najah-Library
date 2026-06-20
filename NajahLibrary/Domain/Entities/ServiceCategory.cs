namespace SmartAdmin.Domain.Entities;

public class ServiceCategory
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameFr { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionFr { get; set; }
    public string? IconClass { get; set; }
    public string? ColorHex { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Service> Services { get; set; } = [];
}
