using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public decimal Amount { get; set; }
    public decimal? PaidAmount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionReference { get; set; }
    public string? ReceiptImageUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    public ServiceRequest Request { get; set; } = null!;
}
