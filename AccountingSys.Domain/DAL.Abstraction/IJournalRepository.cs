using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.Models;

namespace AccountingSys.Domain.DAL.Abstraction
{
    public interface IJournalRepository
    {
        Task<IEnumerable<Journal>> GetAllAsync();

        Task<Journal?> GetByIdAsync(int id);

        Task<Journal?> GetByNumberAsync(string journalNo);

        Task<IEnumerable<JournalLine>> GetLinesByAccountAsync(string accountCode, DateTime? from, DateTime? to);

        Task<IEnumerable<JournalLine>> GetAllLines(DateTime? from, DateTime? to);
        Task AddAsync (Journal journal);
        void UpdateAsync (Journal journal);

        public Task DeleteAsync(string number);
    }
}
