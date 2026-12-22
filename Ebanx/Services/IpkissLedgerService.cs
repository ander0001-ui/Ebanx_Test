namespace Ebanx.Services;

public interface IIpkissLedgerService
{
    void Reset();
    bool TryGetBalance(string accountId, out long balance);
    IpkissTransactionResult Deposit(string destinationId, long amount);
    IpkissTransactionResult Withdraw(string originId, long amount);
    IpkissTransactionResult Transfer(string originId, string destinationId, long amount);
}

public sealed record IpkissAccountResult(string Id, long Balance);
public sealed record IpkissTransactionResult(IpkissAccountResult? Origin, IpkissAccountResult? Destination);

public sealed class IpkissLedgerService : IIpkissLedgerService
{
    private readonly object _sync = new();
    private readonly Dictionary<string, long> _accounts = new(StringComparer.Ordinal);

    public void Reset()
    {
        lock (_sync)
        {
            _accounts.Clear();
        }
    }

    public bool TryGetBalance(string accountId, out long balance)
    {
        lock (_sync)
        {
            return _accounts.TryGetValue(accountId, out balance);
        }
    }

    public IpkissTransactionResult Deposit(string destinationId, long amount)
    {
        lock (_sync)
        {
            ValidateAmount(amount);
            var balance = _accounts.GetValueOrDefault(destinationId) + amount;
            _accounts[destinationId] = balance;
            return new IpkissTransactionResult(null, new IpkissAccountResult(destinationId, balance));
        }
    }

    public IpkissTransactionResult Withdraw(string originId, long amount)
    {
        lock (_sync)
        {
            ValidateAmount(amount);
            if (!_accounts.TryGetValue(originId, out var balance))
                throw new KeyNotFoundException();

            var withdrawn = Math.Min(balance, amount);
            balance -= withdrawn;
            _accounts[originId] = balance;
            return new IpkissTransactionResult(new IpkissAccountResult(originId, balance), null);
        }
    }

    public IpkissTransactionResult Transfer(string originId, string destinationId, long amount)
    {
        lock (_sync)
        {
            ValidateAmount(amount);
            if (!_accounts.TryGetValue(originId, out var originBalance))
                throw new KeyNotFoundException();

            var transferred = Math.Min(originBalance, amount);
            originBalance -= transferred;
            _accounts[originId] = originBalance;

            var destinationBalance = _accounts.GetValueOrDefault(destinationId) + transferred;
            _accounts[destinationId] = destinationBalance;

            return new IpkissTransactionResult(
                new IpkissAccountResult(originId, originBalance),
                new IpkissAccountResult(destinationId, destinationBalance));
        }
    }

    private static void ValidateAmount(long amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
    }
}
