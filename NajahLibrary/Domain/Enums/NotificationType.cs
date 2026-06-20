namespace SmartAdmin.Domain.Enums;

public enum NotificationType
{
    RequestCreated = 1,
    RequestStatusChanged = 2,
    RequestCompleted = 3,
    AppointmentConfirmed = 4,
    AppointmentReminder = 5,
    PaymentReceived = 6,
    GeneralInfo = 7
}

public enum NotificationChannel
{
    InApp = 1,
    Email = 2,
    SMS = 3,
    WhatsApp = 4
}
