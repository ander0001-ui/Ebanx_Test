using Ebanx.Contracts;
using Ebanx.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ebanx.Controllers;

[ApiController]
[Route("accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly IBankService _bankService;

    public AccountsController(IBankService bankService)
    {
        _bankService = bankService;
    }

    [HttpGet]
    public ActionResult<List<AccountResponse>> GetAll()
    {
        var accounts = _bankService.GetAccounts();
        var response = accounts
            .Select(account => new AccountResponse(account.Id, account.Name, account.Balance))
            .ToList();

        return Ok(response);
    }

    [HttpGet("{accountId:guid}")]
    public ActionResult<AccountResponse> GetById(Guid accountId)
    {
        try
        {
            var account = _bankService.GetAccount(accountId);
            return Ok(new AccountResponse(account.Id, account.Name, account.Balance));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult<AccountResponse> Create([FromBody] CreateAccountRequest request)
    {
        try
        {
            var account = _bankService.CreateAccount(request.Name, request.InitialBalance);
            return CreatedAtAction(nameof(GetById), new { accountId = account.Id }, new AccountResponse(account.Id, account.Name, account.Balance));
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountId:guid}/deposit")]
    public ActionResult<AccountResponse> Deposit(Guid accountId, [FromBody] DepositRequest request)
    {
        try
        {
            _bankService.Deposit(accountId, request.Amount);
            var account = _bankService.GetAccount(accountId);
            return Ok(new AccountResponse(account.Id, account.Name, account.Balance));
        }
        catch (Exception ex) when (ex is KeyNotFoundException)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountId:guid}/withdraw")]
    public ActionResult<AccountResponse> Withdraw(Guid accountId, [FromBody] WithdrawRequest request)
    {
        try
        {
            _bankService.Withdraw(accountId, request.Amount);
            var account = _bankService.GetAccount(accountId);
            return Ok(new AccountResponse(account.Id, account.Name, account.Balance));
        }
        catch (Exception ex) when (ex is KeyNotFoundException)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("transfer")]
    public ActionResult<object> Transfer([FromBody] TransferRequest request)
    {
        try
        {
            _bankService.Transfer(request.FromAccountId, request.ToAccountId, request.Amount);

            var origin = _bankService.GetAccount(request.FromAccountId);
            var destination = _bankService.GetAccount(request.ToAccountId);

            return Ok(new
            {
                from = new AccountResponse(origin.Id, origin.Name, origin.Balance),
                to = new AccountResponse(destination.Id, destination.Name, destination.Balance)
            });
        }
        catch (Exception ex) when (ex is KeyNotFoundException)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or ArgumentOutOfRangeException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
