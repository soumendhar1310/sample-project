using BankingSystem.Core.Enums;

namespace BankingSystem.Core.Models;

/// <summary>

/// Auto-generated documentation for the General <c>Hold</c>.

/// </summary>

public class Hold
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public HoldStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    
    public Account? Account { get; set; }
}

// Made with Bob
