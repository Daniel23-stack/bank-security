using Transactions.API.Models;

namespace Transactions.API.Services;

public interface IMessagePublisher
{
    Task PublishTransactionAsync(Transaction transaction);
}

