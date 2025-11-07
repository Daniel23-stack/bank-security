namespace Transactions.API.Models;

public record CreateTransactionRequest(
    string UserId,
    string Merchant,
    decimal Amount,
    string Currency = "USD",
    string TransactionType = "Purchase",
    string? Location = null,
    string? IpAddress = null,
    string? DeviceId = null
);

