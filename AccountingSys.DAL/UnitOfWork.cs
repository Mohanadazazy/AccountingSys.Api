using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.DAL.Data.Contexts;
using AccountingSys.DAL.Repository;
using AccountingSys.Domain.DAL.Abstraction;

namespace AccountingSys.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AccountingDbContext dbContext;

        public IAccountRepository Accounts { get; }

        public IJournalRepository Journals { get; }

        public UnitOfWork(AccountingDbContext dbContext)
        {
            Accounts = new AccountRepository(dbContext);
            Journals = new JournalRepository(dbContext);
            this.dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync();
        }
    }
}
