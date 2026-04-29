namespace BankingSystem.Core.DTOs;

public class HoldRequest
{
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
}

// Made with Bob
