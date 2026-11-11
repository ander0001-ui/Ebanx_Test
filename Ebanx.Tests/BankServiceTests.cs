using Ebanx.Data;
using Ebanx.Services;
using Xunit;

namespace Ebanx.Tests;

public class BankServiceTests
{
    [Fact]
    public void CreateAccount_ShouldCreateAccountWithInitialBalance()
    {
        var service = new BankService(new InMemoryAccountRepository());

        var account = service.CreateAccount("Alice", 100m);

        Assert.Equal("Alice", account.Name);
        Assert.Equal(100m, account.Balance);
        Assert.NotEqual(Guid.Empty, account.Id);
    }

    [Fact]
    public void Deposit_ShouldIncreaseBalance()
    {
        var service = new BankService(new InMemoryAccountRepository());
        var account = service.CreateAccount("Alice", 100m);

        service.Deposit(account.Id, 50m);

        Assert.Equal(150m, service.GetAccount(account.Id).Balance);
    }

    [Fact]
    public void Withdraw_ShouldReduceBalance_WhenEnoughBalanceExists()
    {
        var service = new BankService(new InMemoryAccountRepository());
        var account = service.CreateAccount("Alice", 100m);

        service.Withdraw(account.Id, 30m);

        Assert.Equal(70m, service.GetAccount(account.Id).Balance);
    }

    [Fact]
    public void Withdraw_ShouldThrow_WhenBalanceIsInsufficient()
    {
        var service = new BankService(new InMemoryAccountRepository());
        var account = service.CreateAccount("Alice", 40m);

        var exception = Assert.Throws<InvalidOperationException>(() => service.Withdraw(account.Id, 41m));

        Assert.Equal("Insufficient balance.", exception.Message);
        Assert.Equal(40m, service.GetAccount(account.Id).Balance);
    }

    [Fact]
    public void Transfer_ShouldUpdateSourceAndDestinationBalancesAtomically()
    {
        var service = new BankService(new InMemoryAccountRepository());
        var from = service.CreateAccount("Alice", 200m);
        var to = service.CreateAccount("Bob", 50m);

        service.Transfer(from.Id, to.Id, 75m);

        Assert.Equal(125m, service.GetAccount(from.Id).Balance);
        Assert.Equal(125m, service.GetAccount(to.Id).Balance);
    }

    [Fact]
    public void GetAccount_ShouldThrow_WhenAccountDoesNotExist()
    {
        var service = new BankService(new InMemoryAccountRepository());

        var exception = Assert.Throws<KeyNotFoundException>(() => service.GetAccount(Guid.NewGuid()));

        Assert.Contains("was not found", exception.Message);
    }
}
