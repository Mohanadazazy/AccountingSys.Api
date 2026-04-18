using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSys.Domain.DAL.Abstraction
{
    public interface IUnitOfWork
    {
        public IAccountRepository Accounts { get; }
        public IJournalRepository Journals { get;  }

        Task<int> SaveChangesAsync();
    }
}
