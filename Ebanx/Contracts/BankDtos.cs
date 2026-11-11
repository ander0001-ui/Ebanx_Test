namespace Ebanx.Contracts;

public sealed record CreateAccountRequest(string Name, decimal InitialBalance);
public sealed record DepositRequest(decimal Amount);
public sealed record WithdrawRequest(decimal Amount);
public sealed record TransferRequest(Guid FromAccountId, Guid ToAccountId, decimal Amount);

public sealed record AccountResponse(Guid Id, string Name, decimal Balance);
public sealed record ErrorResponse(string Message, int StatusCode);
