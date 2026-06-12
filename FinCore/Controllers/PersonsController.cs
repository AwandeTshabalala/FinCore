using FinCore.Constants;
using FinCore.Data;
using FinCore.Models;
using FinCore.Repositories;
using FinCore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Numerics;
using System.Reflection.Metadata;

namespace FinCore.Controllers
{
    public class PersonsController : Controller
    {
        private readonly IPersonsRepository _personsRepository;
        private readonly IAccountsRepository _accountsRepository;
        public PersonsController(IPersonsRepository personsRepository, IAccountsRepository accountsRepository)
        {
           _personsRepository = personsRepository;
           _accountsRepository = accountsRepository;
        }
        public async Task <IActionResult> Index()
        {
            var allPersons = await _personsRepository.GetAll();

            var viewModel = new PersonsAccountsViewModel
            {
                Persons = allPersons
            };
            return View(viewModel);
            
        }
        
        [HttpGet]
        public async Task <IActionResult> Create()
        {
            return View(new PersonsAccountsViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Create(PersonsAccountsViewModel pavm)
        {
            
            if (!ModelState.IsValid)
            {
                pavm.Persons = await _personsRepository.GetAll();
                return View("Index", pavm);
            }

                var person = new Persons
                {
                    code = pavm.code,
                    name = pavm.name,
                    surname = pavm.surname,
                    id_number = pavm.id_number
                };
                  await  _personsRepository.Add(person);
                  await  _personsRepository.Save();

            TempData[TempDataConstants.SuccessMessage] = "New person added sucessfully";
                return RedirectToAction("Index");
            }

        [HttpGet]
        public async Task <IActionResult> Edit(int? code)
        {
            if (code == null)
            {
                return NotFound();
            }

            var persons = _personsRepository.GetAll();
            if (persons == null)
            {
                return NotFound();
            }
           
            return View("Edit", persons );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Edit(int code, Persons person)
        {
            if (code != person.code)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var personExists = await _personsRepository.GetById(code);
                if (personExists == null)
                {
                    return NotFound();
                }

                personExists.name = person.name;
                personExists.surname = person.surname;
                personExists.id_number = person.id_number;

                 await   _personsRepository.Update(personExists);
                 await _personsRepository.Save();

                TempData[TempDataConstants.SuccessMessage] = "New details have been updated successfully!";
                 return RedirectToAction("Index", "Persons");
            }

            return View(person);
        }
        
        [HttpGet]
        public async Task <IActionResult> Delete(int? code)
        {
            if (code == null)
            {
                return NotFound();
            }

            var person = await _personsRepository.GetById(code);

            if (person == null)
            {
                return NotFound();
            }

            return View(person);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> DeleteConfirmed(int code)
        {
            var person = await _personsRepository.GetById(code);

            if (person == null)
            {
                return NotFound();
            }

            var accounts = await _accountsRepository.GetAccounts(code);
            
            if (accounts == null)
            {
                return NotFound();
            }

            if (accounts.Any())
            {
                TempData[TempDataConstants.ErrorMessage] = "Cannot perform this action: There are active accounts in your name";

                return RedirectToAction("Index");

            }
                 await  _personsRepository.SoftDeleteAsync(code);
                 await  _personsRepository.Save();
            TempData[TempDataConstants.SuccessMessage] = "Person deleted successfuly.";

            return RedirectToAction("Index");
        }

        public async Task <IActionResult> Details(int code)
        {
            var person = await _personsRepository.GetById(code);

            if (person == null)
            {
                return NotFound();
            }

            var accounts = await _accountsRepository.GetAccounts(code);

            if (accounts == null)
            {
                return NotFound();

            }

            var acvm = new AccountsViewModel
            {
                Persons = person,
                Accounts = accounts,
                
            };

            return View(acvm);
}
        
    }
}
