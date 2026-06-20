using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Services.Interfaces;

public interface INotificationService
{
    Task SendInAppAsync(string userId, string titleAr, string titleFr, string messageAr, string messageFr, NotificationType type, string? actionUrl = null);
    Task SendEmailAsync(string toEmail, string subject, string body);
    Task NotifyRequestStatusChangeAsync(int requestId);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAllReadAsync(string userId);
}
