using FinCore.Data;
using FinCore.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace FinCore.Repositories
{
    public class PersonsRepository : IPersonsRepository
    {
        private readonly ApplicationDbContext _context;
        public PersonsRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task <bool> Delete(Persons person)
        {
            var persons = await _context.Persons.FindAsync(person.code);
            
            if (persons != null)
            {
                person.code = person.code;
                person.name = person.name;
                person.surname = person.surname;
                person.id_number = person.id_number;

                _context.Remove(persons);
                _context.SaveChanges();
            }
            return true;
        }
        
        public async Task <List<Persons>> GetAll()
        {
            var allPersons = await _context.Persons
                .Where(p => p.IsDeleted == false)
                .ToListAsync();
            return allPersons;
        }

        public async Task <Persons> GetById(int code)
        {
            var persons = await _context.Persons.FindAsync(code);
            if(persons == null)
            {
                return new Persons();
            }
            return persons;
        }

        public async Task Add(Persons person)
        {
            _context.Add(person);
            _context.SaveChanges();
            
        }
        public async Task Save()
        {
            _context.SaveChanges();
        }

        public async Task Update (Persons person)
        {
            var persons = await _context.Persons.FindAsync(person.code);
            
            if(persons != null)

            {
                person.code = person.code;
                person.name = person.name;
                person.surname = person.surname;
                person.id_number= person.id_number;
            }
            _context.SaveChanges();
        }
       
        public async Task <Persons> GetPersonsDetails(int code)
        {
            var persons = await _context.Persons
                .Include(a => a.Account)
                .FirstOrDefaultAsync(p => p.code == code);

            if(persons == null)
            {
                return new Persons();
            }
            return persons;
        }

        public async Task<Persons> SoftDeleteAsync(int code)
        {
            var persons = await _context.Persons.FindAsync(code);

            if(persons == null)
            {
                return new Persons();
            }

            if (persons != null)
            {
                persons.IsDeleted = true;
                persons.DeletedAt = DateTime.UtcNow;

            }
            await _context.SaveChangesAsync();
            return persons;
        }

        public Task<string?> GetById(int? code)
        {
            throw new NotImplementedException();
        }
    }
}
