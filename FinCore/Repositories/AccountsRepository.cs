using FinCore.Data;
using FinCore.Models;
using FinCore.ViewModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Repositories
{
    public class AccountsRepository : IAccountsRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountsRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task CreateAccount(Accounts account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.  SaveChangesAsync();
        }

        public async Task <List<Accounts>> GetAccounts(int person_code)
        {
            return await _context.Accounts
                .Where(a => a.person_code == person_code)
                .Where(a => a.IsDeleted == false)
                .OrderByDescending(a => a.person_code)
                .ToListAsync();
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAccount(Accounts account)
        {
            var userAccount = await _context.Accounts.FindAsync(account.code);
            
            if (userAccount != null)
            {
                account.outstanding_balance =  account.outstanding_balance;
                account.is_active = account.is_active;
            }
           await _context.SaveChangesAsync();
        }
        public async Task <Accounts> GetAccountsWithTransactions(int code)
        { 
            var accounts = await _context.Accounts
                .Include(a => a.Transactions)
                .OrderByDescending(a => a.code == code)
                .FirstOrDefaultAsync();
           
            if (accounts == null)
            {
                return new Accounts();
            }
            return accounts;
        }
        public async Task<Accounts> GetAccountsDetails(int? code)
        {
            var accounts = await _context.Accounts
                .Include(a => a.Persons)
                .Include(a => a.Transactions)
                .Where(a => a.IsDeleted == false)
                .FirstOrDefaultAsync(a => a.code == code); 

            return accounts ?? new Accounts();
        }

        public async Task <Accounts> CloseAccount(int code)
        {
            var account = await _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefaultAsync(m => m.code == code);
            if(account == null)
            {
                return new Accounts();
            }
            return account;
        }

        public async Task ReopenAccount (int code)
        {
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.code == code);
            if(account != null)
            {
                account.is_active = true;
                _context.Accounts.Update(account);
            }
        }
        public async Task<Accounts> SoftDelete(Accounts account)
        {
            var accounts = await _context.Accounts.FindAsync(account.code);

            if(accounts != null)

            {
                accounts.IsDeleted = true;
                accounts.DeletedAt = DateTime.UtcNow;
                _context.Update(accounts);
            }

            await _context.SaveChangesAsync();
            return account;
        }

    }
}
