using AspNetCoreGeneratedDocument;
using FinCore.Constants;
using FinCore.Data;
using FinCore.Models;
using FinCore.Repositories;
using FinCore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System.CodeDom.Compiler;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Intrinsics.X86;

namespace FinCore.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountsRepository _accountsRepository;
        private readonly IPersonsRepository _personsRepository;
        public AccountsController(IAccountsRepository accountsRepository, IPersonsRepository personsRepository)
        {
            _accountsRepository = accountsRepository;
            _personsRepository = personsRepository;
        }
        public async Task <IActionResult> Index(int person_code)
        {
            var accounts = await _accountsRepository.GetAccounts(person_code);
            return View(accounts);
        }

        [HttpGet]
        public async Task <IActionResult> Create (int person_code)
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int person_code, AccountsViewModel avm)
        {
            string generatedAccountNumber = new Random().Next(100000000, 999999999).ToString();

            var availAccounts = await _accountsRepository.GetAccounts(person_code);
           
            if (availAccounts.Any(a => a.account_number == generatedAccountNumber))
            {
                generatedAccountNumber = new Random().Next(100000000, 999999999).ToString();
            }

            var account = new Accounts()
            {
                account_number = generatedAccountNumber,
                outstanding_balance = 0,
                person_code = person_code,
                is_active = true,
                Persons = null
            };

            await _accountsRepository.CreateAccount(account);
            await _accountsRepository.Save();

            TempData[TempDataConstants.SuccessMessage] = $"New account {generatedAccountNumber} has been created succussfully.";
            return RedirectToAction("Details", "Persons", new {code = person_code });
        }

        [HttpGet]
        public async Task <IActionResult> Delete(int? code)
        {
            if (code == null)
            {
                return NotFound();
            }

            var account = _accountsRepository.GetAccounts(code.Value);

            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }
        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> DeleteConfirmed(int code)
        {   
            var account = await _accountsRepository.GetAccountsWithTransactions(code);

            if (account == null)
            {
                return NotFound();
            }

            if (account.outstanding_balance != 0)
            {
                TempData[TempDataConstants.ErrorMessage] = "User has active accounts";

                return RedirectToAction("Details", "Persons", new { code = account.person_code });

            }
            if (account.Transactions.Any())
            {
                ModelState.AddModelError("", "Cannot delete an account that has transactions");
            }

            await _accountsRepository.SoftDelete(account);
            await  _accountsRepository.Save();
            TempData[TempDataConstants.SuccessMessage] = "Record has been removed successfully";

            return RedirectToAction("Details", "Persons", new { code = account.person_code });
        }
        public async Task<IActionResult> Details(int person_code, AccountsViewModel avm)

        {
            var account = await _accountsRepository.GetAccountsDetails(person_code);
            if (account == null)

            {
                return NotFound();
            }

            decimal creditsSum = 0;
            decimal debitsSum = 0;

            if (account.Transactions != null)

            {
                foreach (var tnst in account.Transactions)

                {
                    string type = tnst.transaction_type?.Trim().ToLower() ?? string.Empty;

                    if (type == "debit")
                    {
                        debitsSum += tnst.amount;
                    }

                    else if (type == "credit")
                    {
                        creditsSum += tnst.amount;
                    }
                }

            }

            var viewModel = new AccountsViewModel

            {
                code = account.code,
                person_code = account.person_code,
                account_number = account.account_number,
                outstanding_balance = account.outstanding_balance,
                is_active = account.is_active,
                Transactions = account.Transactions?.ToList() ?? new List<Transactions>(),

                TotalDebits = debitsSum,
                TotalCredits = creditsSum

            };

            return View(viewModel);

        }

        [HttpGet]
        public IActionResult Close(int code)
        {
            if (code == null)
            {
                return NotFound();
            }

            var account = _accountsRepository.CloseAccount(code);

            if (account == null)

            {
                return NotFound();
            }

            return View(account); 
        }
        
        [HttpPost, ActionName("Close")]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> CloseConfirmed(int code)
        {
            var account = await _accountsRepository.CloseAccount(code);

            if (account == null)
            {
                return NotFound();
            }
            
            if (account.outstanding_balance != 0)
            {
                TempData[TempDataConstants.ErrorMessage] = "Action cannot to done. You still have an active account";
                return RedirectToAction("Details","Transactions", new { account.code });
            }

            account.is_active = false;
           await _accountsRepository.UpdateAccount(account);
           await _accountsRepository.Save();

            TempData[TempDataConstants.SuccessMessage] = "Account deactivated successfully.";
            return RedirectToAction("Details", "Transactions", new { code = account.code });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reopen (int code)
        {
            {
                var account = await _accountsRepository.GetAccounts(code);

                if (account == null)

                {
                    return NotFound();
                }

                await _accountsRepository.ReopenAccount(code);
                await _accountsRepository.Save();
                
                TempData[TempDataConstants.SuccessMessage] = "Welcome back! Account has been successfully restored";
                return RedirectToAction("Details", "Transactions", new { code = code });

            }

        }

    }
}
