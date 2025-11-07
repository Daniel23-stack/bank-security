using FraudDecision.API.Configuration;
using FraudDecision.API.Models;
using Microsoft.Extensions.Options;

namespace FraudDecision.API.Services;

public class FraudDecisionEngine : IFraudDecisionEngine
{
    private readonly FraudDecisionSettings _settings;
    private readonly ILogger<FraudDecisionEngine> _logger;

    public FraudDecisionEngine(IOptions<FraudDecisionSettings> settings, ILogger<FraudDecisionEngine> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public Task<string> EvaluateTransactionAsync(Transaction transaction, double fraudScore)
    {
        var riskLevel = DetermineRiskLevel(fraudScore);
        string status;

        // Business rules
        if (fraudScore >= _settings.HighRiskThreshold)
        {
            status = _settings.EnableAutoBlocking ? "Blocked" : "Suspicious";
            _logger.LogWarning("Transaction {TransactionId} blocked due to high fraud score {FraudScore}",
                transaction.Id, fraudScore);
        }
        else if (fraudScore >= _settings.MediumRiskThreshold)
        {
            status = "UnderReview";
            _logger.LogInformation("Transaction {TransactionId} flagged for review with fraud score {FraudScore}",
                transaction.Id, fraudScore);
        }
        else if (transaction.Amount > _settings.MaxAmountForAutoApproval && fraudScore > 0.3)
        {
            status = "UnderReview";
            _logger.LogInformation("Transaction {TransactionId} flagged for review due to high amount {Amount}",
                transaction.Id, transaction.Amount);
        }
        else
        {
            status = "Approved";
            _logger.LogInformation("Transaction {TransactionId} approved with fraud score {FraudScore}",
                transaction.Id, fraudScore);
        }

        return Task.FromResult(status);
    }

    public string DetermineRiskLevel(double fraudScore)
    {
        if (fraudScore >= _settings.HighRiskThreshold)
            return "High";
        if (fraudScore >= _settings.MediumRiskThreshold)
            return "Medium";
        return "Low";
    }
}


