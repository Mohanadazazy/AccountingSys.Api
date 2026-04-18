using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.DAL.Data.Contexts;
using AccountingSys.Domain.DAL.Abstraction;
using AccountingSys.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountingSys.DAL.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AccountingDbContext dbContext;

        public AccountRepository(AccountingDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        

        public async Task<IEnumerable<Account>> GetAllAsync()
        {
           return await dbContext.Accounts.AsNoTracking().OrderBy(A => A.Code).ToListAsync();
        }

        public async Task<Account?> GetByCodeAsync(string code)
        {
            return await dbContext.Accounts.FirstOrDefaultAsync(A=> A.Code == code);
        }

        public async Task AddAsync(Account account)
        {
            await dbContext.Accounts.AddAsync(account);
        }

        public void UpdateAsync(Account account)
        {
            dbContext.Accounts.Update(account);
        }

        public async Task DeleteAsync(string code)
        {
            var account = await dbContext.Accounts.FirstOrDefaultAsync(A => A.Code == code);
            if (account is not null)
            {
                dbContext.Accounts.Remove(account);
            }
        }
        
    }
}
