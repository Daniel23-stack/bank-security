using Transactions.API.Models;

namespace Transactions.API.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(string id);
    Task<IEnumerable<Transaction>> GetAllAsync(int page = 1, int pageSize = 50);
    Task<IEnumerable<Transaction>> GetByUserIdAsync(string userId, int page = 1, int pageSize = 50);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<Transaction> UpdateAsync(string id, Transaction transaction);
    Task<bool> DeleteAsync(string id);
}

