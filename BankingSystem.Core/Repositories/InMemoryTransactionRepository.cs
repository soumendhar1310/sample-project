using BankingSystem.Core.Interfaces;
using BankingSystem.Core.Models;

namespace BankingSystem.Core.Repositories;

/// <summary>

/// Auto-generated documentation for the Repository <c>InMemoryTransactionRepository</c>.

/// </summary>

public class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();
    private readonly object _lock = new();

    public Task<Transaction?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(transaction);
        }
    }

    /// <summary>

    /// Auto-generated documentation for <c>GetByAccountIdAsync</c>.

    /// </summary>

    public Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId)
    {
        lock (_lock)
        {
            var transactions = _transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TransactionDate)
                .ToList();
            return Task.FromResult<IEnumerable<Transaction>>(transactions);
        }
    }

    /// <summary>

    /// Auto-generated documentation for <c>CreateAsync</c>.

    /// </summary>

    public Task<Transaction> CreateAsync(Transaction transaction)
    {
        lock (_lock)
        {
            _transactions.Add(transaction);
            return Task.FromResult(transaction);
        }
    }
}

// Made with Bob
