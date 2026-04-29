using BankingSystem.Core.Enums;

namespace BankingSystem.Core.DTOs;

/// <summary>

/// Auto-generated documentation for the General <c>AccountResponse</c>.

/// </summary>

public class AccountResponse
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountHolderName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal AvailableBalance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

// Made with Bob
