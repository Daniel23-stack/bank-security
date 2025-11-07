using FraudDecision.API.Configuration;
using FraudDecision.API.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FraudDecision.API.Services;

public class TransactionService : ITransactionService
{
    private readonly IMongoCollection<Transaction> _transactions;
    private readonly IMongoCollection<FraudAlert> _alerts;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
        IMongoDatabase database,
        IOptions<DatabaseSettings> settings,
        ILogger<TransactionService> logger)
    {
        _transactions = database.GetCollection<Transaction>(settings.Value.TransactionsCollectionName);
        _alerts = database.GetCollection<FraudAlert>(settings.Value.AlertsCollectionName);
        _logger = logger;
    }

    public async Task<Transaction?> GetTransactionAsync(string transactionId)
    {
        return await _transactions.Find(t => t.Id == transactionId).FirstOrDefaultAsync();
    }

    public async Task UpdateTransactionStatusAsync(string transactionId, string status, double? fraudScore)
    {
        var filter = Builders<Transaction>.Filter.Eq(t => t.Id, transactionId);
        var update = Builders<Transaction>.Update
            .Set(t => t.Status, status)
            .Set(t => t.FraudScore, fraudScore);

        await _transactions.UpdateOneAsync(filter, update);
        _logger.LogInformation("Updated transaction {TransactionId} status to {Status} with fraud score {FraudScore}",
            transactionId, status, fraudScore);
    }

    public async Task CreateFraudAlertAsync(Transaction transaction, double fraudScore, string reason)
    {
        var alert = new FraudAlert
        {
            TransactionId = transaction.Id!,
            UserId = transaction.UserId,
            Amount = transaction.Amount,
            FraudScore = fraudScore,
            Reason = reason,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        await _alerts.InsertOneAsync(alert);
        _logger.LogWarning("Created fraud alert for transaction {TransactionId} with score {FraudScore}",
            transaction.Id, fraudScore);
    }
}

public class FraudAlert
{
    [MongoDB.Bson.Serialization.Attributes.BsonId]
    [MongoDB.Bson.Serialization.Attributes.BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string? Id { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public double FraudScore { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}


