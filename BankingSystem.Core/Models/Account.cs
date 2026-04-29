using BankingSystem.Core.Enums;

namespace BankingSystem.Core.Models;

/// <summary>

/// Auto-generated documentation for the General <c>Account</c>.

/// </summary>

public class Account
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal AvailableBalance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public List<Transaction> Transactions { get; set; } = new();
    public List<Hold> Holds { get; set; } = new();
}

// Made with Bob
