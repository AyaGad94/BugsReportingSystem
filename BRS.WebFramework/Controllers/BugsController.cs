
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Services.Bugs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    ///  BugsSeverities . Possible values: 1_Critical, 2_High, 3_Medium,4_Low
    ///
    ///  BugsStatuses . Possible values: 1_ToDo, 2_In Review, 3_Done
    ///  
    ///  Bug Priorities . Possible values: 1_High, 2_Medium, 3_Low
    /// </summary>




    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly IBugService _bugService;

        public BugsController(IBugService bugService)
        {
            _bugService = bugService;
        }

        // POST /api/projects/{projectId}/bugs
        [HttpPost("/api/projects/{projectId}/bugs")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> CreateBug(
            int projectId,
            [FromForm] BugCreateDto dto,
            [FromForm] List<IFormFile>? attachments)
        {
            var bug = await _bugService.CreateAsync(projectId, dto, attachments);
            return Ok(bug);
        }

        // PUT /api/bugs/{bugId}
        [HttpPut("{bugId}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> UpdateBug(
            int bugId,
            [FromBody] BugUpdateDto dto)
        {
            var bug = await _bugService.UpdateAsync(bugId, dto);
            if (bug == null) return NotFound();
            return Ok(bug);
        }

        // GET /api/bugs/{bugId}
        [HttpGet("{bugId}")]
        public async Task<IActionResult> GetBug(int bugId)
        {
            var bug = await _bugService.GetByIdAsync(bugId);
            if (bug == null) return NotFound();
            return Ok(bug);
        }

        // GET /api/bugs
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAllBugs()
        {
            var bugs = await _bugService.GetAllAsync();
            return Ok(bugs);
        }

        // DELETE /api/bugs/{bugId}
        [HttpDelete("{bugId}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> DeleteBug(int bugId)
        {
            var result = await _bugService.DeleteAsync(bugId);
            if (!result) return NotFound();
            return Ok(new { message = $"Bug with ID {bugId} has been deleted successfully" });
        }
    }
}
