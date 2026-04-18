using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.Models;

namespace AccountingSys.Domain.DAL.Abstraction
{
    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllAsync();

        Task<Account?> GetByCodeAsync(string code);

        Task AddAsync(Account account);

        void UpdateAsync(Account account);

        Task DeleteAsync(string code);
    }
}
