using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Domain.Entities;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string TitleAr { get; set; } = string.Empty;
    public string TitleFr { get; set; } = string.Empty;
    public string MessageAr { get; set; } = string.Empty;
    public string MessageFr { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public NotificationChannel Channel { get; set; } = NotificationChannel.InApp;
    public bool IsRead { get; set; }
    public string? ActionUrl { get; set; }
    public string? RelatedEntityId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
