// Entities/Payment.cs
namespace Entities.Model;

public class Payment
{
    public int Id { get; set; }
    public long Amount { get; set; }

    public string Status { get; set; } = "Pending"; // Pending / Paid

    public string? StripeSessionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}