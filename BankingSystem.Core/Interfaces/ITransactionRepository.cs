using BankingSystem.Core.Models;

namespace BankingSystem.Core.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id);
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId);
    Task<Transaction> CreateAsync(Transaction transaction);
}

// Made with Bob
