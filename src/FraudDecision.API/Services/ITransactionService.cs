using FraudDecision.API.Models;

namespace FraudDecision.API.Services;

public interface ITransactionService
{
    Task<Transaction?> GetTransactionAsync(string transactionId);
    Task UpdateTransactionStatusAsync(string transactionId, string status, double? fraudScore);
    Task CreateFraudAlertAsync(Transaction transaction, double fraudScore, string reason);
}


