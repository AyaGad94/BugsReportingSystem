using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugAttachmentsController : ControllerBase
    {
        private readonly IBugAttachmentService _service;

        public BugAttachmentsController(IBugAttachmentService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var attachments = await _service.GetAllAsync();
            return Ok(attachments);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var attachment = await _service.GetByIdAsync(id);
            if (attachment == null) return NotFound();
            return Ok(attachment);
        }

        [HttpGet("bug/{bugId}")]
        public async Task<IActionResult> GetByBugId(int bugId)
        {
            var attachments = await _service.GetByBugIdAsync(bugId);
            return Ok(attachments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BugAttachmentDto dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BugAttachmentDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var updated = await _service.UpdateAsync(dto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
