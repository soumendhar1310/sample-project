using BankingSystem.Core.Enums;

namespace BankingSystem.Core.Models;

/// <summary>

/// Auto-generated documentation for the General <c>Transaction</c>.

/// </summary>

public class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public Account? Account { get; set; }
}

// Made with Bob
