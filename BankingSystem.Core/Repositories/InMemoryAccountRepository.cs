using BankingSystem.Core.Interfaces;
using BankingSystem.Core.Models;

namespace BankingSystem.Core.Repositories;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts = new();
    private readonly object _lock = new();

    public Task<Account?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            var account = _accounts.FirstOrDefault(a => a.Id == id);
            return Task.FromResult(account);
        }
    }

    public Task<Account?> GetByAccountNumberAsync(string accountNumber)
    {
        lock (_lock)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            return Task.FromResult(account);
        }
    }

    public Task<IEnumerable<Account>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Account>>(_accounts.ToList());
        }
    }

    public Task<Account> CreateAsync(Account account)
    {
        lock (_lock)
        {
            _accounts.Add(account);
            return Task.FromResult(account);
        }
    }

    public Task<Account> UpdateAsync(Account account)
    {
        lock (_lock)
        {
            var existingAccount = _accounts.FirstOrDefault(a => a.Id == account.Id);
            if (existingAccount != null)
            {
                var index = _accounts.IndexOf(existingAccount);
                _accounts[index] = account;
            }
            return Task.FromResult(account);
        }
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var account = _accounts.FirstOrDefault(a => a.Id == id);
            if (account != null)
            {
                _accounts.Remove(account);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}

// Made with Bob
