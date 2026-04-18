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
    public class JournalRepository : IJournalRepository
    {
        private readonly AccountingDbContext dbContext;

        public JournalRepository(AccountingDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        

        public async Task<IEnumerable<Journal>> GetAllAsync()
        {
            return await dbContext.Journals
                .Include(J => J.Lines).ThenInclude(L => L.Account)
                .AsNoTracking()
                .OrderBy(J => J.Date)
                .ToListAsync();
        }

        public async Task<Journal?> GetByIdAsync(int id)
        {
            return await dbContext.Journals
                .Include(J => J.Lines).ThenInclude(L => L.Account)
                .FirstOrDefaultAsync(J => J.Id == id);
        }

        public async Task<Journal?> GetByNumberAsync(string journalNo)
        {
            return await dbContext.Journals.FirstOrDefaultAsync(J => J.JournalNo == journalNo);
        }

        public async Task<IEnumerable<JournalLine>> GetLinesByAccountAsync(string accountCode, DateTime? from, DateTime? to)
        {
            var query =  dbContext.JournalLines
                .Include(L => L.Journal)
                .Where(L => L.AccountCode == accountCode && L.Journal.IsPosted);

            if(from.HasValue) query = query.Where(L => L.Journal.Date >= from.Value);
            if(to.HasValue) query = query.Where(L => L.Journal.Date <= to.Value);

            return await query.AsNoTracking().ToListAsync();
        }
        public async Task<IEnumerable<JournalLine>> GetAllLines(DateTime? from, DateTime? to)
        {
            var query = dbContext.JournalLines
               .Include(L => L.Journal)
               .Where(L => L.Journal.IsPosted);

            if (from.HasValue) query = query.Where(L => L.Journal.Date >= from.Value);
            if (to.HasValue) query = query.Where(L => L.Journal.Date <= to.Value);

            return await query.ToListAsync();

        }

        public async Task AddAsync(Journal journal)
        {
            await dbContext.Journals.AddAsync(journal);
        }
        public void UpdateAsync(Journal journal)
        {
             dbContext.Journals.Update(journal);
        }

        public async Task DeleteAsync(string number)
        {
            var journal = await GetByNumberAsync(number);

            if (journal is not null)
                dbContext.Remove(journal);
        }
    }
}
