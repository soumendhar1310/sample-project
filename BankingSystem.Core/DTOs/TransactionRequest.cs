namespace BankingSystem.Core.DTOs;

/// <summary>

/// Auto-generated documentation for the General <c>TransactionRequest</c>.

/// </summary>

public class TransactionRequest
{
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class DepositRequest : TransactionRequest { }

public class WithdrawalRequest : TransactionRequest { }

public class TransferRequest : TransactionRequest
{
    public string ToAccountNumber { get; set; } = string.Empty;
}

// Made with Bob
