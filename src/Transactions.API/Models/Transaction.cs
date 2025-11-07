using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Transactions.API.Models;

public class Transaction
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    public required string UserId { get; set; }

    [BsonElement("merchant")]
    public required string Merchant { get; set; }

    [BsonElement("amount")]
    public decimal Amount { get; set; }

    [BsonElement("currency")]
    public string Currency { get; set; } = "USD";

    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [BsonElement("transactionType")]
    public string TransactionType { get; set; } = "Purchase"; // Purchase, Withdrawal, Transfer, etc.

    [BsonElement("status")]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Suspicious

    [BsonElement("fraudScore")]
    public double? FraudScore { get; set; }

    [BsonElement("location")]
    public string? Location { get; set; }

    [BsonElement("ipAddress")]
    public string? IpAddress { get; set; }

    [BsonElement("deviceId")]
    public string? DeviceId { get; set; }
}

