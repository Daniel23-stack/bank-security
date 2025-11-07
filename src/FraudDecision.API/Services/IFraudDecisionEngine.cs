using FraudDecision.API.Models;

namespace FraudDecision.API.Services;

public interface IFraudDecisionEngine
{
    Task<string> EvaluateTransactionAsync(Transaction transaction, double fraudScore);
    string DetermineRiskLevel(double fraudScore);
}


