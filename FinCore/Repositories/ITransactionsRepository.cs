using FinCore.Models;

namespace FinCore.Repositories
{
    public interface ITransactionsRepository
    {
        Task AddTransactions(Transactions transaction);
        Task<List<Transactions>> GetTrans(int account_code);
        Task<Transactions> GetById(int acccount_code);
        Task<Transactions> GetTransDetails(int account_code);
        Task Save(); 

    }
}
