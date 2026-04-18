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
    public class ReportingService
    {
        private readonly IUnitOfWork unitOfWork;

        public ReportingService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<TrialBalanceDto> GetTrialBalanceAsync(DateTime from, DateTime to)
        {
            var accounts = (await unitOfWork.Accounts.GetAllAsync()).Where(a => a.IsLeaf).ToList();

            var rows = new List<TrialBalanceRow>();

            foreach (var account in accounts)
            {
                var openingLines = await unitOfWork.Journals.GetLinesByAccountAsync(account.Code, null, from.AddDays(-1));
                var movementLines = await unitOfWork.Journals.GetLinesByAccountAsync(account.Code, from, to);

                var oDr = openingLines.Sum(l => l.Debit);
                var oCr = openingLines.Sum(l => l.Credit);
                var mDr = movementLines.Sum(l => l.Debit);
                var mCr = movementLines.Sum(l => l.Credit);

                var closingDr = oDr + mDr;
                var closingCr = oCr + mCr;


                // Net to one side
                decimal netDr = 0, netCr = 0;
                if (closingDr >= closingCr) netDr = closingDr - closingCr;
                else netCr = closingCr - closingDr;

                if (oDr == 0 && oCr == 0 && mDr == 0 && mCr == 0) continue;

                rows.Add(new TrialBalanceRow(
                    account.Code,
                    account.Name,
                    oDr,
                    oCr,
                    mDr,
                    mCr,
                    closingDr,
                    closingCr));

            }
            return new TrialBalanceDto(from, to, rows,
            rows.Sum(r => r.ClosingDr),
            rows.Sum(r => r.ClosingCr));
        }

        public async Task<IncomeStatementDto> GetIncomeStatementAsync(DateTime from, DateTime to)
        {
            var accounts = (await unitOfWork.Accounts.GetAllAsync()).Where(a => a.IsLeaf).ToList();

            async Task<List<IncomeStatementLineDto>> GetLines(AccountType type)
            {
                var result = new List<IncomeStatementLineDto>();
                foreach (var acc in accounts.Where(a => a.Type == type))
                {
                    var lines = await unitOfWork.Journals.GetLinesByAccountAsync(acc.Code, from, to);
                    var amount = lines.Sum(l => l.Credit) - lines.Sum(l => l.Debit);
                    if (amount != 0)
                        result.Add(new IncomeStatementLineDto(acc.Code, acc.Name, amount));
                }
                return result;
            }

            var revenues = await GetLines(AccountType.Revenue);
            var cogs = await GetLines(AccountType.Expense); // you can split COGS later
            var opex = new List<IncomeStatementLineDto>();  // extend as needed

            var grossProfit = revenues.Sum(r => r.Amount) + cogs.Sum(c => c.Amount);
            var opProfit = grossProfit - opex.Sum(o => o.Amount);

            return new IncomeStatementDto(from, to, revenues, cogs, opex,
                grossProfit, opProfit, opProfit);
        }

        public async Task<BalanceSheetDto> GetBalanceSheetAsync(DateTime asOf)
        {
            var accounts = (await unitOfWork.Accounts.GetAllAsync())
                .Where(a => a.IsLeaf)
                .ToList();

            var journalLines = await unitOfWork.Journals
                .GetAllLines(null, asOf);

            var grouped = journalLines
                .GroupBy(x => x.AccountCode)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Debit = g.Sum(x => x.Debit),
                        Credit = g.Sum(x => x.Credit)
                    });

            decimal GetBalance(Account acc)
            {
                if (!grouped.TryGetValue(acc.Code, out var value))
                    return 0;

                return acc.Type switch
                {
                    AccountType.Asset => value.Debit - value.Credit,
                    AccountType.Expense => value.Debit - value.Credit,
                    AccountType.Liability => value.Credit - value.Debit,
                    AccountType.Equity => value.Credit - value.Debit,
                    AccountType.Revenue => value.Credit - value.Debit,
                    _ => 0
                };
            }

            BalanceSheetSectionDto BuildSection(string label, AccountType type)
            {
                var lines = accounts
                    .Where(a => a.Type == type)
                    .Select(acc =>
                    {
                        var bal = GetBalance(acc);
                        return new BalanceSheetLineDto(acc.Code, acc.Name, bal);
                    })
                    .Where(x => x.Balance != 0)
                    .ToList();

                return new BalanceSheetSectionDto(
                    label,
                    lines,
                    lines.Sum(x => x.Balance)
                );
            }

            var assets = BuildSection("Assets", AccountType.Asset);
            var liabilities = BuildSection("Liabilities", AccountType.Liability);
            var equity = BuildSection("Equity", AccountType.Equity);

            // 🔥 IMPORTANT FIX: include Revenue/Expense into Equity (retained earnings effect)
            var revenue = accounts
                .Where(a => a.Type == AccountType.Revenue)
                .Sum(a => GetBalance(a));

            var expense = accounts
                .Where(a => a.Type == AccountType.Expense)
                .Sum(a => GetBalance(a));

            var netIncome = revenue - expense;

            var totalEquity = equity.Total + netIncome;

            return new BalanceSheetDto(
                asOf,
                assets,
                liabilities,
                new BalanceSheetSectionDto("Equity", equity.Lines, totalEquity),
                assets.Total,
                liabilities.Total + totalEquity
            );
        }
    }
}
