using FinCore.Data;
using FinCore.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace FinCore.Repositories
{
    public class TransactionsRepository : ITransactionsRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionsRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddTransactions(Transactions transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }
        public async Task<Transactions> GetById(int acccount_code)
        {
            var trans = await _context.Transactions.FindAsync(acccount_code);
            if(trans == null)
            {
                return new Transactions();
            }
            return trans;
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<List<Transactions>> GetTrans(int account_code)
        {
            var transaction = await _context.Transactions.Where(t => t.code == account_code).ToListAsync();
            return transaction;

        }
        public async Task<Transactions> GetTransDetails(int account_code)
        {
            var accounts = await _context.Transactions
               .Include(a => a.Account)
               .FirstOrDefaultAsync(p => p.code == account_code);

            return accounts;
        }
    }
  }   
  
