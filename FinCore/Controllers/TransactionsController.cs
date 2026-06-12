using FinCore.Constants;
using FinCore.Data;
using FinCore.Models;
using FinCore.Repositories;
using FinCore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FinCore.Controllers
{
    public class TransactionsController : Controller
    {

        private readonly ITransactionsRepository _transactionsRepository;
        private readonly IAccountsRepository _accountsRepository;

        public TransactionsController(ITransactionsRepository transactionsrepository, IAccountsRepository accountsRepository)
        {
            _transactionsRepository = transactionsrepository;
            _accountsRepository = accountsRepository;
        }
        public async Task<IActionResult> Index(int account_code)
        {
            var accounts = await _transactionsRepository.GetTrans(account_code);
            return View(accounts);

        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new TransactionsViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionsViewModel tvm)
        {
            if (ModelState.IsValid)
            {
                var accounts = await _accountsRepository.GetAccountsDetails(tvm.account_code);

                if (accounts == null)
                {
                    return NotFound();
                }

                if (tvm.amount == 0)
                {
                    ModelState.AddModelError("amount", "Transaction amount cannot be zero.");
                    return View(tvm);
                }

                if (tvm.transaction_type == "Debit")
                {
                    if (accounts.outstanding_balance < tvm.amount)
                    {
                        TempData[TempDataConstants.ErrorMessage] = "Insufficient funds. Please withdraw money within your funds.";
                        return RedirectToAction("Details", "Transactions", new { code = tvm.account_code });

                    }
                    accounts.outstanding_balance -= tvm.amount;
                }

                if (tvm.transaction_type == "Credit")
                {
                    accounts.outstanding_balance += tvm.amount;
                }

                var transaction = new Transactions

                {
                    code = tvm.code,
                    account_code = tvm.account_code,
                    transaction_date = DateTime.Now,
                    transaction_type = tvm.transaction_type,
                    capture_date = tvm.capture_date,
                    amount = tvm.amount,
                    description = tvm.description,

                };

                await _transactionsRepository.AddTransactions(transaction);
                await _accountsRepository.UpdateAccount(accounts);
                await _transactionsRepository.Save();

                TempData[TempDataConstants.SuccessMessage] = "Transaction entry added successfully!";
                return RedirectToAction("Details", "Transactions", new { code = tvm.account_code });
            }

            return View(tvm);
        }

        [HttpGet]
        public IActionResult Edit(int account_code)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Edit()
        {
            return View();
        }
        public async Task<IActionResult> Details(int code)
        {
            var account = await _accountsRepository.GetAccountsDetails(code);
            if (account == null || account.code == 0)
            {
                return NotFound();
            }
            decimal creditsSum = 0;
            decimal debitsSum = 0;

            if (account.Transactions != null)
            {
                foreach (var tnst in account.Transactions)
                {

                    string transactionType = tnst.transaction_type?.Trim().ToLower() ?? string.Empty;
                    if (transactionType == "debit")
                    {
                        debitsSum += tnst.amount;
                    }
                    else if (transactionType == "credit")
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
                IsDeleted = account.IsDeleted,
                DeletedAt = account.DeletedAt.GetValueOrDefault(),
                Transactions = account.Transactions?.ToList() ?? new List<Transactions>(),

                TotalDebits = debitsSum,
                TotalCredits = creditsSum
            };

            return View(viewModel);
        }
    }
}