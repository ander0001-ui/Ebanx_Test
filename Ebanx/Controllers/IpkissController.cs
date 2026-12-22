using Ebanx.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ebanx.Controllers;

[ApiController]
public sealed class IpkissController : ControllerBase
{
    private readonly IIpkissLedgerService _ledger;

    public IpkissController(IIpkissLedgerService ledger)
    {
        _ledger = ledger;
    }

    [HttpPost("reset")]
    [Produces("text/plain")]
    public ActionResult Reset()
    {
        _ledger.Reset();
        return Ok("OK");
    }

    [HttpGet("balance")]
    [Produces("text/plain")]
    public ActionResult GetBalance([FromQuery(Name = "account_id")] string account_id)
    {
        if (string.IsNullOrWhiteSpace(account_id))
            return NotFound("0");

        if (!_ledger.TryGetBalance(account_id, out var balance))
            return NotFound("0");

        return Ok(balance.ToString());
    }

    [HttpPost("event")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public ActionResult ProcessEvent([FromBody] IpkissEventRequest request)
    {
        if (request.Amount < 0)
            return BadRequest("0");

        if (request.Type is "withdraw" or "transfer" && string.IsNullOrWhiteSpace(request.Origin))
            return BadRequest("0");

        if (request.Type is "deposit" or "transfer" && string.IsNullOrWhiteSpace(request.Destination))
            return BadRequest("0");

        try
        {
            IpkissTransactionResult result = request.Type switch
            {
                "deposit" => _ledger.Deposit(request.Destination!, request.Amount),
                "withdraw" => _ledger.Withdraw(request.Origin!, request.Amount),
                "transfer" => _ledger.Transfer(request.Origin!, request.Destination!, request.Amount),
                _ => throw new ArgumentException("Unknown event type.")
            };

            object response = request.Type switch
            {
                "deposit" => new
                {
                    destination = new { id = result.Destination!.Id, balance = result.Destination.Balance }
                },
                "withdraw" => new
                {
                    origin = new { id = result.Origin!.Id, balance = result.Origin.Balance }
                },
                "transfer" => new
                {
                    origin = new { id = result.Origin!.Id, balance = result.Origin.Balance },
                    destination = new { id = result.Destination!.Id, balance = result.Destination.Balance }
                },
                _ => throw new ArgumentException("Unknown event type.")
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (KeyNotFoundException)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return Content("0", "text/plain");
        }
        catch (ArgumentException)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return Content("0", "text/plain");
        }
    }
}

public sealed record IpkissEventRequest
{
    public required string Type { get; init; }
    public string? Origin { get; init; }
    public string? Destination { get; init; }
    public long Amount { get; init; }
}
