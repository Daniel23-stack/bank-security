namespace FraudDecision.API.Configuration;

public class FraudDecisionSettings
{
    public double HighRiskThreshold { get; set; } = 0.8;
    public double MediumRiskThreshold { get; set; } = 0.5;
    public decimal MaxAmountForAutoApproval { get; set; } = 1000.00m;
    public bool EnableAutoBlocking { get; set; } = true;
}


