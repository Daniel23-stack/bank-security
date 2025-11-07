using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Transactions.API.Configuration;
using Transactions.API.Models;

namespace Transactions.API.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly IMongoCollection<Transaction> _transactions;

    public TransactionRepository(IMongoDatabase database, IOptions<DatabaseSettings> settings)
    {
        _transactions = database.GetCollection<Transaction>(settings.Value.TransactionsCollectionName);
    }

    public async Task<Transaction?> GetByIdAsync(string id)
    {
        return await _transactions.Find(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync(int page = 1, int pageSize = 50)
    {
        return await _transactions
            .Find(_ => true)
            .SortByDescending(t => t.Timestamp)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByUserIdAsync(string userId, int page = 1, int pageSize = 50)
    {
        return await _transactions
            .Find(t => t.UserId == userId)
            .SortByDescending(t => t.Timestamp)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        await _transactions.InsertOneAsync(transaction);
        return transaction;
    }

    public async Task<Transaction> UpdateAsync(string id, Transaction transaction)
    {
        await _transactions.ReplaceOneAsync(t => t.Id == id, transaction);
        return transaction;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _transactions.DeleteOneAsync(t => t.Id == id);
        return result.DeletedCount > 0;
    }
}

