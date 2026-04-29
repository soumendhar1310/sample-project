namespace BankingSystem.Core.DTOs;

/// <summary>

/// Auto-generated documentation for the General <c>HoldRequest</c>.

/// </summary>

public class HoldRequest
{
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
}

// Made with Bob
