using BankingSystem.Core.DTOs;
using BankingSystem.Core.Enums;
using BankingSystem.Core.Interfaces;
using BankingSystem.Core.Models;

namespace BankingSystem.Core.Services;

/// <summary>

/// Auto-generated documentation for the Service <c>AccountService</c>.

/// </summary>

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IHoldRepository _holdRepository;

    public AccountService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IHoldRepository holdRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _holdRepository = holdRepository;
    }

    /// <summary>

    /// Auto-generated documentation for <c>CreateAccountAsync</c>.

    /// </summary>

    public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request)
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = GenerateAccountNumber(),
            AccountHolderName = request.AccountHolderName,
            Balance = request.InitialDeposit,
            AvailableBalance = request.InitialDeposit,
            Status = AccountStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var createdAccount = await _accountRepository.CreateAsync(account);

        if (request.InitialDeposit > 0)
        {
            await CreateTransactionAsync(createdAccount.Id, TransactionType.Deposit, 
                request.InitialDeposit, "Initial deposit", createdAccount.Balance);
        }

        return MapToResponse(createdAccount);
    }

    /// <summary>

    /// Auto-generated documentation for <c>GetAccountAsync</c>.

    /// </summary>

    public async Task<AccountResponse?> GetAccountAsync(Guid id)
    {
        var account = await _accountRepository.GetByIdAsync(id);
        return account != null ? MapToResponse(account) : null;
    }

    /// <summary>

    /// Auto-generated documentation for <c>GetAccountByNumberAsync</c>.

    /// </summary>

    public async Task<AccountResponse?> GetAccountByNumberAsync(string accountNumber)
    {
        var account = await _accountRepository.GetByAccountNumberAsync(accountNumber);
        return account != null ? MapToResponse(account) : null;
    }

    /// <summary>

    /// Auto-generated documentation for <c>GetAllAccountsAsync</c>.

    /// </summary>

    public async Task<IEnumerable<AccountResponse>> GetAllAccountsAsync()
    {
        var accounts = await _accountRepository.GetAllAsync();
        return accounts.Select(MapToResponse);
    }

    /// <summary>

    /// Auto-generated documentation for <c>DepositAsync</c>.

    /// </summary>

    public async Task<AccountResponse> DepositAsync(Guid accountId, DepositRequest request)
    {
        var account = await _accountRepository.GetByIdAsync(accountId)
            ?? throw new InvalidOperationException("Account not found");

        if (account.Status != AccountStatus.Active)
            throw new InvalidOperationException("Account is not active");

        account.Balance += request.Amount;
        account.AvailableBalance += request.Amount;
        account.UpdatedAt = DateTime.UtcNow;

        await _accountRepository.UpdateAsync(account);
        await CreateTransactionAsync(accountId, TransactionType.Deposit, 
            request.Amount, request.Description, account.Balance);

        return MapToResponse(account);
    }

    /// <summary>

    /// Auto-generated documentation for <c>WithdrawAsync</c>.

    /// </summary>

    public async Task<AccountResponse> WithdrawAsync(Guid accountId, WithdrawalRequest request)
    {
        var account = await _accountRepository.GetByIdAsync(accountId)
            ?? throw new InvalidOperationException("Account not found");

        if (account.Status != AccountStatus.Active)
            throw new InvalidOperationException("Account is not active");

        if (account.AvailableBalance < request.Amount)
            throw new InvalidOperationException("Insufficient available balance");

        account.Balance -= request.Amount;
        account.AvailableBalance -= request.Amount;
        account.UpdatedAt = DateTime.UtcNow;

        await _accountRepository.UpdateAsync(account);
        await CreateTransactionAsync(accountId, TransactionType.Withdrawal, 
            request.Amount, request.Description, account.Balance);

        return MapToResponse(account);
    }

    /// <summary>

    /// Auto-generated documentation for <c>TransferAsync</c>.

    /// </summary>

    public async Task<AccountResponse> TransferAsync(Guid fromAccountId, TransferRequest request)
    {
        var fromAccount = await _accountRepository.GetByIdAsync(fromAccountId)
            ?? throw new InvalidOperationException("Source account not found");

        var toAccount = await _accountRepository.GetByAccountNumberAsync(request.ToAccountNumber)
            ?? throw new InvalidOperationException("Destination account not found");

        if (fromAccount.Status != AccountStatus.Active || toAccount.Status != AccountStatus.Active)
            throw new InvalidOperationException("One or both accounts are not active");

        if (fromAccount.AvailableBalance < request.Amount)
            throw new InvalidOperationException("Insufficient available balance");

        // Debit from source
        fromAccount.Balance -= request.Amount;
        fromAccount.AvailableBalance -= request.Amount;
        fromAccount.UpdatedAt = DateTime.UtcNow;

        // Credit to destination
        toAccount.Balance += request.Amount;
        toAccount.AvailableBalance += request.Amount;
        toAccount.UpdatedAt = DateTime.UtcNow;

        await _accountRepository.UpdateAsync(fromAccount);
        await _accountRepository.UpdateAsync(toAccount);

        var referenceNumber = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
        
        await CreateTransactionAsync(fromAccountId, TransactionType.Transfer, 
            request.Amount, $"Transfer to {request.ToAccountNumber}: {request.Description}", 
            fromAccount.Balance, referenceNumber);
        
        await CreateTransactionAsync(toAccount.Id, TransactionType.Transfer, 
            request.Amount, $"Transfer from {fromAccount.AccountNumber}: {request.Description}", 
            toAccount.Balance, referenceNumber);

        return MapToResponse(fromAccount);
    }

    /// <summary>

    /// Auto-generated documentation for <c>PlaceHoldAsync</c>.

    /// </summary>

    public async Task<Hold> PlaceHoldAsync(Guid accountId, HoldRequest request)
    {
        var account = await _accountRepository.GetByIdAsync(accountId)
            ?? throw new InvalidOperationException("Account not found");

        if (account.Status != AccountStatus.Active)
            throw new InvalidOperationException("Account is not active");

        if (account.AvailableBalance < request.Amount)
            throw new InvalidOperationException("Insufficient available balance for hold");

        var hold = new Hold
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Amount = request.Amount,
            Reason = request.Reason,
            Status = HoldStatus.Active,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = request.ExpiresAt
        };

        account.AvailableBalance -= request.Amount;
        account.UpdatedAt = DateTime.UtcNow;

        await _accountRepository.UpdateAsync(account);
        await _holdRepository.CreateAsync(hold);
        await CreateTransactionAsync(accountId, TransactionType.Hold, 
            request.Amount, $"Hold placed: {request.Reason}", account.Balance);

        return hold;
    }

    /// <summary>

    /// Auto-generated documentation for <c>ReleaseHoldAsync</c>.

    /// </summary>

    public async Task<Hold> ReleaseHoldAsync(Guid accountId, Guid holdId)
    {
        var account = await _accountRepository.GetByIdAsync(accountId)
            ?? throw new InvalidOperationException("Account not found");

        var hold = await _holdRepository.GetByIdAsync(holdId)
            ?? throw new InvalidOperationException("Hold not found");

        if (hold.AccountId != accountId)
            throw new InvalidOperationException("Hold does not belong to this account");

        if (hold.Status != HoldStatus.Active)
            throw new InvalidOperationException("Hold is not active");

        hold.Status = HoldStatus.Released;
        hold.ReleasedAt = DateTime.UtcNow;

        account.AvailableBalance += hold.Amount;
        account.UpdatedAt = DateTime.UtcNow;

        await _holdRepository.UpdateAsync(hold);
        await _accountRepository.UpdateAsync(account);
        await CreateTransactionAsync(accountId, TransactionType.ReleaseHold, 
            hold.Amount, $"Hold released: {hold.Reason}", account.Balance);

        return hold;
    }

    /// <summary>

    /// Auto-generated documentation for <c>GetTransactionsAsync</c>.

    /// </summary>

    public async Task<IEnumerable<Transaction>> GetTransactionsAsync(Guid accountId)
    {
        return await _transactionRepository.GetByAccountIdAsync(accountId);
    }

    public async Task<IEnumerable<Hold>> GetActiveHoldsAsync(Guid accountId)
    {
        return await _holdRepository.GetActiveHoldsByAccountIdAsync(accountId);
    }

    private async Task CreateTransactionAsync(Guid accountId, TransactionType type, 
        decimal amount, string description, decimal balanceAfter, string? referenceNumber = null)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Type = type,
            Amount = amount,
            BalanceAfter = balanceAfter,
            Description = description,
            ReferenceNumber = referenceNumber,
            TransactionDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.CreateAsync(transaction);
    }

    private static string GenerateAccountNumber()
    {
        return $"ACC{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";
    }

    private static AccountResponse MapToResponse(Account account)
    {
        return new AccountResponse
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            AccountHolderName = account.AccountHolderName,
            Balance = account.Balance,
            AvailableBalance = account.AvailableBalance,
            Status = account.Status,
            CreatedAt = account.CreatedAt
        };
    }
}

// Made with Bob
