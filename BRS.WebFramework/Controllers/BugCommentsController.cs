using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Bugs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    /// ParentCommentId Value = Null means this comment is Parent Comment not A reply
    /// </summary>


    [ApiController]
    [Route("api/[controller]")]
    public class BugCommentsController : ControllerBase
    {
        private readonly IBugCommentService _service;

        public BugCommentsController(IBugCommentService service)
        {
            _service = service;
        }

       
        [HttpPost("{id}/upvote")]
        public async Task<IActionResult> Upvote(int id, [FromQuery] int userId)
        {
            var success = await _service.VoteAsync(id, userId, true);
            if (!success) return NotFound();
            return Ok(new { message = "Upvoted successfully" });
        }

        
        [HttpPost("{id}/downvote")]
        public async Task<IActionResult> Downvote(int id, [FromQuery] int userId)
        {
            var success = await _service.VoteAsync(id, userId, false);
            if (!success) return NotFound();
            return Ok(new { message = "Downvoted successfully" });
        }

        // Threaded comments for a bug
        [HttpGet("bug/{bugId}/threaded")]
        public async Task<IActionResult> GetThreadedByBugId(int bugId)
        {
            var comments = await _service.GetThreadedCommentsByBugIdAsync(bugId);
            return Ok(comments);
        }

        // Example: GET /api/BugComments/25
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _service.GetByIdAsync(id);

            if (comment == null)
                return NotFound();

            return Ok(comment);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBugCommentDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{parentId}/replies")]
        public async Task<IActionResult> Reply(int parentId, [FromBody] CreateBugCommentDto dto)
        {
            dto.ParentCommentId = parentId;
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateBugCommentDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return Ok(new { message = $"Bug Comment with ID {id} has been updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = $"Bug comment with ID {id} has been deleted successfully" });
        }
    }
}
