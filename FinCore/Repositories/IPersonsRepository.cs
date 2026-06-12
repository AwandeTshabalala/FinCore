using FinCore.Models;
using System.Runtime.InteropServices;

namespace FinCore.Repositories
{
    public interface IPersonsRepository
    {
        Task<List<Persons>> GetAll();
        Task<Persons> GetById(int code);
        Task Add(Persons person);
        Task Update(Persons person);
        Task<bool> Delete(Persons person);
        Task Save();
        Task<Persons> GetPersonsDetails(int code);
        Task<Persons> SoftDeleteAsync(int code);
        Task<string?> GetById(int? code);
    }
}
