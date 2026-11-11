using Ebanx.Models;

namespace Ebanx.Data;

public interface IAccountRepository
{
    IReadOnlyCollection<Account> GetAll();
    Account? GetById(Guid id);
    void Add(Account account);
}
