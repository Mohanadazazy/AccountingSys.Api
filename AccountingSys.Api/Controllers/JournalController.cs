using AccountingSys.BLL.Services;
using AccountingSys.Domain.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSys.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JournalController : ControllerBase
    {
        private readonly JournalService journalService;

        public JournalController(JournalService journalService)
        {
            this.journalService = journalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var journals = await journalService.GetAllAsync();
            return Ok(journals);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var journal = await journalService.GetByIdAsync(id);
            return journal is null ? NotFound() : Ok(journal);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJournalRequest req)
        {
            var journal = await journalService.CreateAsync(req);
            return CreatedAtAction(nameof(GetById), new { id = journal.Id }, journal); ;
        }

        [HttpPost("{id:int}/post")]
        public async Task<IActionResult> Post(int id)
        {
            await journalService.PostAsync(id);
            return Ok(new { message = $"Journal {id} posted successfully." });
        }

        [HttpDelete("{number}")]
        public async Task Delete(string number)
        {
             await journalService.DeleteAsync(number);
        }
    }
}
