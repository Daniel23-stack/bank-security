namespace Transactions.API.Models;

public record TransactionResponse(
    string Id,
    string UserId,
    string Merchant,
    decimal Amount,
    string Currency,
    DateTime Timestamp,
    string TransactionType,
    string Status,
    double? FraudScore,
    string? Location,
    string? IpAddress,
    string? DeviceId
);

