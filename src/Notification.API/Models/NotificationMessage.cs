namespace Notification.API.Models;

public class NotificationMessage
{
    public string TransactionId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string AlertType { get; set; } = "FraudAlert"; // FraudAlert, TransactionBlocked, SuspiciousActivity
    public string Message { get; set; } = string.Empty;
    public double FraudScore { get; set; }
    public decimal Amount { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}


