using FinCore.Models;

namespace FinCore.Repositories
{
    public interface IAccountsRepository
    {
        Task<List<Accounts>> GetAccounts(int code);
        Task CreateAccount(Accounts accounts);
        Task UpdateAccount(Accounts account);
        Task Save();
        Task <Accounts> GetAccountsWithTransactions(int code);
        Task<Accounts> GetAccountsDetails(int? code);
        Task<Accounts> CloseAccount(int code);
        Task ReopenAccount(int code);
        Task<Accounts> SoftDelete(Accounts account);
      
    }
}
