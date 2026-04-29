using BankingSystem.Core.Models;

namespace BankingSystem.Core.Interfaces;

public interface IHoldRepository
{
    Task<Hold?> GetByIdAsync(Guid id);
    Task<IEnumerable<Hold>> GetActiveHoldsByAccountIdAsync(Guid accountId);
    Task<Hold> CreateAsync(Hold hold);
    Task<Hold> UpdateAsync(Hold hold);
}

// Made with Bob
