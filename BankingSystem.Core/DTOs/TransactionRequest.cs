namespace BankingSystem.Core.DTOs;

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
