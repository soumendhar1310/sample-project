using BankingSystem.Core.Enums;
using BankingSystem.Core.Interfaces;
using BankingSystem.Core.Models;

namespace BankingSystem.Core.Repositories;

public class InMemoryHoldRepository : IHoldRepository
{
    private readonly List<Hold> _holds = new();
    private readonly object _lock = new();

    public Task<Hold?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            var hold = _holds.FirstOrDefault(h => h.Id == id);
            return Task.FromResult(hold);
        }
    }

    public Task<IEnumerable<Hold>> GetActiveHoldsByAccountIdAsync(Guid accountId)
    {
        lock (_lock)
        {
            var holds = _holds
                .Where(h => h.AccountId == accountId && h.Status == HoldStatus.Active)
                .OrderByDescending(h => h.CreatedAt)
                .ToList();
            return Task.FromResult<IEnumerable<Hold>>(holds);
        }
    }

    public Task<Hold> CreateAsync(Hold hold)
    {
        lock (_lock)
        {
            _holds.Add(hold);
            return Task.FromResult(hold);
        }
    }

    public Task<Hold> UpdateAsync(Hold hold)
    {
        lock (_lock)
        {
            var existingHold = _holds.FirstOrDefault(h => h.Id == hold.Id);
            if (existingHold != null)
            {
                var index = _holds.IndexOf(existingHold);
                _holds[index] = hold;
            }
            return Task.FromResult(hold);
        }
    }
}

// Made with Bob
