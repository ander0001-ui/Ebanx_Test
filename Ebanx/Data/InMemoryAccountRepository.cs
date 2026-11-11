using Ebanx.Models;

namespace Ebanx.Data;

public sealed class InMemoryAccountRepository : IAccountRepository
{
    private readonly Dictionary<Guid, Account> _accounts = new();

    public IReadOnlyCollection<Account> GetAll() => _accounts.Values.ToList();

    public Account? GetById(Guid id) => _accounts.TryGetValue(id, out var account) ? account : null;

    public void Add(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        _accounts[account.Id] = account;
    }
}
