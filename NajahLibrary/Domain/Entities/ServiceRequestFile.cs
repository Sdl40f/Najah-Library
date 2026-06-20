namespace SmartAdmin.Domain.Entities;

public class ServiceRequestFile
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string? Description { get; set; }
    public bool IsClientUpload { get; set; } = true;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public ServiceRequest Request { get; set; } = null!;
}
