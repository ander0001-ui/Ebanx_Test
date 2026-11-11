namespace Ebanx.Models;

public sealed class Account
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Balance { get; private set; }

    public Account(Guid id, string name, decimal balance)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Account id cannot be empty.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account name is required.", nameof(name));

        if (balance < 0)
            throw new ArgumentOutOfRangeException(nameof(balance), "Initial balance cannot be negative.");

        Id = id;
        Name = name;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than zero.");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");

        if (amount > Balance)
            throw new InvalidOperationException("Insufficient balance.");

        Balance -= amount;
    }
}
