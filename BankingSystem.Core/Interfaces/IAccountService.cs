using BankingSystem.Core.DTOs;
using BankingSystem.Core.Models;

namespace BankingSystem.Core.Interfaces;

public interface IAccountService
{
    Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request);
    Task<AccountResponse?> GetAccountAsync(Guid id);
    Task<AccountResponse?> GetAccountByNumberAsync(string accountNumber);
    Task<IEnumerable<AccountResponse>> GetAllAccountsAsync();
    Task<AccountResponse> DepositAsync(Guid accountId, DepositRequest request);
    Task<AccountResponse> WithdrawAsync(Guid accountId, WithdrawalRequest request);
    Task<AccountResponse> TransferAsync(Guid fromAccountId, TransferRequest request);
    Task<Hold> PlaceHoldAsync(Guid accountId, HoldRequest request);
    Task<Hold> ReleaseHoldAsync(Guid accountId, Guid holdId);
    Task<IEnumerable<Transaction>> GetTransactionsAsync(Guid accountId);
    Task<IEnumerable<Hold>> GetActiveHoldsAsync(Guid accountId);
}

// Made with Bob
