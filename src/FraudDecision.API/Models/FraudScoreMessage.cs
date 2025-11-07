namespace FraudDecision.API.Models;

public class FraudScoreMessage
{
    public string TransactionId { get; set; } = string.Empty;
    public double FraudScore { get; set; }
    public DateTime Timestamp { get; set; }
    public string? ModelVersion { get; set; }
}


