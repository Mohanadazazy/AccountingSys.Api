using AccountingSys.BLL.Services;
using AccountingSys.Domain.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSys.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AccountService accountService;

        public AccountController(AccountService accountService)
        {
            this.accountService = accountService;
        }



        [HttpGet("code-scheme")]
        public IActionResult GetCodeScheme() => Ok(new
        {
            description = "Account codes are numeric. The first digit determines the account type.",
            scheme = new[]
        {
            new { prefix = "1", type = "Asset",     example = "1000 (root) → 1100 (Cash) → 1110 (Petty Cash)" },
            new { prefix = "2", type = "Liability",  example = "2000 (root) → 2100 (Payables) → 2110 (Trade Payables)" },
            new { prefix = "3", type = "Equity",     example = "3000 (root) → 3100 (Capital) → 3110 (Paid-in Capital)" },
            new { prefix = "4", type = "Revenue",    example = "4000 (root) → 4100 (Sales) → 4110 (Product Sales)" },
            new { prefix = "5", type = "Expense",    example = "5000 (root) → 5100 (COGS) → 5110 (Raw Materials)" },
        },
            rules = new[]
        {
            "Code must be numeric digits only (no dashes or letters).",
            "Code must be at least 4 digits.",
            "Child code must be longer than its parent code.",
            "Child code must share the same first digit as its parent.",
            "Type can be omitted — it will be inferred from the first digit of the code.",
        }
        });

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accounts = await accountService.GetAllAccountsAsync();
            return Ok(accounts);
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var account = await accountService.GetByCodeAsync(code);
            return Ok(account);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountRequest req)
        {
            var created = await accountService.CreateFromCodeAsync(req);
            return CreatedAtAction(nameof(GetByCode), new { code = created.Code }, created);
        }
        [HttpDelete("{code}")]
        public async Task Delete(string code)
        {
            await accountService.DeleteAsync(code);
        }
    }
}
