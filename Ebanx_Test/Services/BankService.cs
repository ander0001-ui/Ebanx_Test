using Ebanx.Data;
using Ebanx.Models;

namespace Ebanx.Services;

public interface IBankService
{
    IReadOnlyCollection<Account> GetAccounts();
    Account GetAccount(Guid id);
    Account CreateAccount(string name, decimal initialBalance);
    void Deposit(Guid accountId, decimal amount);
    void Withdraw(Guid accountId, decimal amount);
    void Transfer(Guid fromAccountId, Guid toAccountId, decimal amount);
}

public sealed class BankService : IBankService
{
    private readonly IAccountRepository _accountRepository;

    public BankService(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public IReadOnlyCollection<Account> GetAccounts() => _accountRepository.GetAll();

    public Account GetAccount(Guid id)
    {
        var account = _accountRepository.GetById(id);

        if (account is null)
            throw new KeyNotFoundException($"Account {id} was not found.");

        return account;
    }

    public Account CreateAccount(string name, decimal initialBalance)
    {
        var account = new Account(Guid.NewGuid(), name, initialBalance);
        _accountRepository.Add(account);
        return account;
    }

    public void Deposit(Guid accountId, decimal amount)
    {
        var account = GetAccount(accountId);
        account.Deposit(amount);
    }

    public void Withdraw(Guid accountId, decimal amount)
    {
        var account = GetAccount(accountId);
        account.Withdraw(amount);
    }

    public void Transfer(Guid fromAccountId, Guid toAccountId, decimal amount)
    {
        if (fromAccountId == toAccountId)
            throw new InvalidOperationException("Source and destination accounts must be different.");

        var source = GetAccount(fromAccountId);
        var destination = GetAccount(toAccountId);

        source.Withdraw(amount);
        destination.Deposit(amount);
    }
}
