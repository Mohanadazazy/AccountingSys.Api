using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccountingSys.Domain.DAL.Abstraction;
using AccountingSys.Domain.DTOs;
using AccountingSys.Domain.Models;

namespace AccountingSys.BLL.Services
{
    public class JournalService
    {
        private readonly IUnitOfWork unitOfWork;

        public JournalService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<JournalDto>> GetAllAsync()
        {
            var journals = await unitOfWork.Journals.GetAllAsync();
            return journals.Select(Map);

        }

        public async Task<JournalDto?> GetByIdAsync(int id)
        {
            var journal = await unitOfWork.Journals.GetByIdAsync(id);
            return journal == null ? null : Map(journal);
        }

        public async Task<JournalDto> CreateAsync(CreateJournalRequest req)
        {
            Validate(req);

            if(await unitOfWork.Journals.GetByNumberAsync(req.JournalNo) is not null)
            {
                throw new InvalidOperationException($"Journal {req.JournalNo} already exists.");
            }

            foreach (var line in req.Lines)
            {
                var acc = await unitOfWork.Accounts.GetByCodeAsync(line.AccountCode)
                    ?? throw new KeyNotFoundException($"Account {line.AccountCode} not found.");

                if(!acc.IsLeaf)
                    throw new InvalidOperationException($"Account {line.AccountCode} is not a leaf account.");
            }

            var journal = new Journal
            {
                JournalNo = req.JournalNo,
                Date = req.Date.Date,
                Description = req.Description,
                IsPosted = false,
                Lines = req.Lines.Select(l => new JournalLine
                {
                    AccountCode = l.AccountCode,
                    Debit = l.Debit,
                    Credit = l.Credit,
                    CostCenter = l.CostCentre,
                    Explanation = l.Explanation
                }).ToList()
            };

            await unitOfWork.Journals.AddAsync(journal);
            await unitOfWork.SaveChangesAsync();
            return Map(journal);
        }

        public async Task PostAsync(int id)
        {
            var journal = await unitOfWork.Journals.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Journal {id} not found.");
            if (journal.IsPosted)
                throw new InvalidOperationException("Journal is already posted.");
            journal.IsPosted = true;
            unitOfWork.Journals.UpdateAsync(journal);
            await unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(string number)
        {
            await unitOfWork.Journals.DeleteAsync(number);
        }

        private static void Validate(CreateJournalRequest req)
        {
            if (!req.Lines.Any())
                throw new ArgumentException("Journal must have at least one line.");

            var totalDr = req.Lines.Sum(l => l.Debit);
            var totalCr = req.Lines.Sum(l => l.Credit);

            if (totalDr != totalCr)
                throw new ArgumentException(
                    $"Journal is not balanced. Debit={totalDr:F2} Credit={totalCr:F2}.");
        }

        private JournalDto Map(Journal journal)
        {
            return new
                (
                    journal.Id,
                    journal.JournalNo,
                    journal.Date,
                    journal.Description,
                    journal.IsPosted,
                    journal.Lines.Select(l => new JournalLineDto(
                        l.AccountCode,
                        l.Account?.Name ?? string.Empty,
                        l.Debit,
                        l.Credit,
                        l.CostCenter,
                        l.Explanation
                        )).ToList()
                );
        }
    }
}
