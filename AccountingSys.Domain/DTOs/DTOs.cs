using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSys.Domain.DTOs
{
    // ── Accounts ──────────────────────────────────────────────────────────────────
    public record AccountDto(string Code, string Name, string? ParentCode, string Type, bool IsLeaf);
    /// <summary>
    /// Type is optional — if omitted it is inferred from the first digit of Code.
    /// 1xxx=Asset  2xxx=Liability  3xxx=Equity  4xxx=Revenue  5xxx=Expense
    /// </summary>
    public record CreateAccountRequest(string Code, string Name, string? ParentCode, string? Type = null);

    // ── Journal Entry ──────────────────────────────────────────────────────────────
    public record JournalLineRequest(
        string AccountCode,
        decimal Debit,
        decimal Credit,
        string? CostCentre,
        string? Explanation);

    public record CreateJournalRequest(
        string JournalNo,
        DateTime Date,
        string Description,
        List<JournalLineRequest> Lines);

    public record JournalDto(
        int Id,
        string JournalNo,
        DateTime Date,
        string Description,
        bool IsPosted,
        List<JournalLineDto> Lines);

    public record JournalLineDto(
        string AccountCode,
        string AccountName,
        decimal Debit,
        decimal Credit,
        string? CostCentre,
        string? Explanation);

    // ── Trial Balance ──────────────────────────────────────────────────────────────
    public record TrialBalanceRow(
        string Code,
        string AccountName,
        decimal OpeningDr,
        decimal OpeningCr,
        decimal MovementDr,
        decimal MovementCr,
        decimal ClosingDr,
        decimal ClosingCr);

    public record TrialBalanceDto(
        DateTime From,
        DateTime To,
        List<TrialBalanceRow> Rows,
        decimal TotalDr,
        decimal TotalCr);

    // ── Income Statement ───────────────────────────────────────────────────────────
    public record IncomeStatementLineDto(string Code, string Name, decimal Amount);

    public record IncomeStatementDto(
        DateTime From,
        DateTime To,
        List<IncomeStatementLineDto> Revenues,
        List<IncomeStatementLineDto> CostOfGoodsSold,
        List<IncomeStatementLineDto> OperatingExpenses,
        decimal GrossProfit,
        decimal OperatingProfit,
        decimal NetProfit);

    // ── Balance Sheet ──────────────────────────────────────────────────────────────
    public record BalanceSheetSectionDto(string Name, List<BalanceSheetLineDto> Lines, decimal Total);
    public record BalanceSheetLineDto(string Code, string Name, decimal Balance);

    public record BalanceSheetDto(
        DateTime AsOf,
        BalanceSheetSectionDto Assets,
        BalanceSheetSectionDto Liabilities,
        BalanceSheetSectionDto Equity,
        decimal TotalAssets,
        decimal TotalLiabilitiesAndEquity);
}
