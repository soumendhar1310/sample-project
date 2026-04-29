using BankingSystem.Core.DTOs;
using BankingSystem.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(IAccountService accountService, ILogger<AccountsController> logger)
    {
        _accountService = accountService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AccountResponse>> CreateAccount([FromBody] CreateAccountRequest request)
    {
        try
        {
            var account = await _accountService.CreateAccountAsync(request);
            return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AccountResponse>> GetAccount(Guid id)
    {
        try
        {
            var account = await _accountService.GetAccountAsync(id);
            if (account == null)
                return NotFound(new { error = "Account not found" });

            return Ok(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting account");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("number/{accountNumber}")]
    public async Task<ActionResult<AccountResponse>> GetAccountByNumber(string accountNumber)
    {
        try
        {
            var account = await _accountService.GetAccountByNumberAsync(accountNumber);
            if (account == null)
                return NotFound(new { error = "Account not found" });

            return Ok(account);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting account by number");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AccountResponse>>> GetAllAccounts()
    {
        try
        {
            var accounts = await _accountService.GetAllAccountsAsync();
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all accounts");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/deposit")]
    public async Task<ActionResult<AccountResponse>> Deposit(Guid id, [FromBody] DepositRequest request)
    {
        try
        {
            var account = await _accountService.DepositAsync(id, request);
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing deposit");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost("{id}/withdraw")]
    public async Task<ActionResult<AccountResponse>> Withdraw(Guid id, [FromBody] WithdrawalRequest request)
    {
        try
        {
            var account = await _accountService.WithdrawAsync(id, request);
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing withdrawal");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost("{id}/transfer")]
    public async Task<ActionResult<AccountResponse>> Transfer(Guid id, [FromBody] TransferRequest request)
    {
        try
        {
            var account = await _accountService.TransferAsync(id, request);
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing transfer");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost("{id}/holds")]
    public async Task<ActionResult> PlaceHold(Guid id, [FromBody] HoldRequest request)
    {
        try
        {
            var hold = await _accountService.PlaceHoldAsync(id, request);
            return Ok(hold);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error placing hold");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpPost("{id}/holds/{holdId}/release")]
    public async Task<ActionResult> ReleaseHold(Guid id, Guid holdId)
    {
        try
        {
            var hold = await _accountService.ReleaseHoldAsync(id, holdId);
            return Ok(hold);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error releasing hold");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    [HttpGet("{id}/transactions")]
    public async Task<ActionResult> GetTransactions(Guid id)
    {
        try
        {
            var transactions = await _accountService.GetTransactionsAsync(id);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transactions");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}/holds")]
    public async Task<ActionResult> GetActiveHolds(Guid id)
    {
        try
        {
            var holds = await _accountService.GetActiveHoldsAsync(id);
            return Ok(holds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting holds");
            return BadRequest(new { error = ex.Message });
        }
    }
}

// Made with Bob
