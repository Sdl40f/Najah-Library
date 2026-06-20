using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using SmartAdmin.Data;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.Services.Implementations;

public class NotificationService(AppDbContext db, IConfiguration config, ILogger<NotificationService> logger) : INotificationService
{
    public async Task SendInAppAsync(string userId, string titleAr, string titleFr, string messageAr, string messageFr, NotificationType type, string? actionUrl = null)
    {
        var notification = new Notification
        {
            UserId = userId,
            TitleAr = titleAr,
            TitleFr = titleFr,
            MessageAr = messageAr,
            MessageFr = messageFr,
            Type = type,
            Channel = NotificationChannel.InApp,
            ActionUrl = actionUrl
        };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var settings = config.GetSection("Email");
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings["FromName"] ?? "Najah Library", settings["FromAddress"] ?? "no-reply@najahlib.ma"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(settings["Host"] ?? "smtp.gmail.com", int.Parse(settings["Port"] ?? "587"), false);
            await client.AuthenticateAsync(settings["Username"], settings["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "فشل إرسال البريد إلى {Email}", toEmail);
        }
    }

    public async Task NotifyRequestStatusChangeAsync(int requestId)
    {
        var request = await db.ServiceRequests
            .Include(r => r.Service)
            .Include(r => r.Client).ThenInclude(c => c.User)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null) return;

        var statusLabel = request.Status switch
        {
            RequestStatus.UnderReview => "قيد المراجعة",
            RequestStatus.InProgress => "قيد الإنجاز",
            RequestStatus.Completed => "مكتمل",
            RequestStatus.Rejected => "مرفوض",
            _ => "تم التحديث"
        };

        await SendInAppAsync(
            request.Client.UserId,
            "تحديث حالة طلبك",
            "Mise à jour de votre demande",
            $"طلبك رقم {request.TrackingNumber} للخدمة {request.Service.NameAr} أصبح الآن: {statusLabel}",
            $"Votre demande {request.TrackingNumber} est maintenant: {statusLabel}",
            NotificationType.RequestStatusChanged,
            $"/requests/track/{request.TrackingNumber}"
        );

        if (!string.IsNullOrEmpty(request.Client.User.Email))
            await SendEmailAsync(request.Client.User.Email, $"تحديث طلبك {request.TrackingNumber} - SmartAdmin",
                $"<h2>مرحباً {request.Client.User.FullName}</h2><p>طلبك <strong>{request.TrackingNumber}</strong> أصبح الآن: <strong>{statusLabel}</strong></p>");
    }

    public async Task<int> GetUnreadCountAsync(string userId)
        => await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task MarkAllReadAsync(string userId)
    {
        var notifications = await db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in notifications) { n.IsRead = true; n.ReadAt = DateTime.UtcNow; }
        await db.SaveChangesAsync();
    }
}
