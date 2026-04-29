namespace BankingSystem.Core.DTOs;

public class CreateAccountRequest
{
    public string AccountHolderName { get; set; } = string.Empty;
    public decimal InitialDeposit { get; set; }
}

// Made with Bob
