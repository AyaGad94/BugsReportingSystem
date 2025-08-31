using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Bugs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugHistoriesController : ControllerBase
    {
        private readonly IBugHistoryService _service;

        public BugHistoriesController(IBugHistoryService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
      
        public async Task<IActionResult> GetAll()
        {
            var histories = await _service.GetAllAsync(); 
            return Ok(histories);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("ByBug/{bugId}")]
        public async Task<IActionResult> GetByBugId(int bugId) =>
            Ok(await _service.GetByBugIdAsync(bugId));

        [HttpPost]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Create([FromBody] BugHistoryDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Update(int id, [FromBody] BugHistoryDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
