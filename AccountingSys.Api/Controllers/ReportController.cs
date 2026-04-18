using AccountingSys.BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSys.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly ReportingService reportingService;

        public ReportController(ReportingService reportingService)
        {
            this.reportingService = reportingService;
        }

        [HttpGet("trial-balance")]
        public async Task<IActionResult> TrialBalance([FromQuery] DateTime from,[FromQuery] DateTime to)
        {
            var trialBalance = await reportingService.GetTrialBalanceAsync(from, to);
            return Ok(trialBalance);
        }

        [HttpGet("income-statement")]
        public async Task<IActionResult> IncomeStatement([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var incomeStatement = await reportingService.GetIncomeStatementAsync(from, to);
            return Ok(incomeStatement);
        }

        [HttpGet("balance-sheet")]
        public async Task<IActionResult> BalanceSheet([FromQuery] DateTime asOf)
        {
            var balanceSheet = await reportingService.GetBalanceSheetAsync(asOf);
            return Ok(balanceSheet);
        }
    }
}
