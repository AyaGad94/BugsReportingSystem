using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Services.Bugs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.Interfaces;

namespace BRS.WebFramework.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugCommentsController : ControllerBase
    {
        private readonly IBugCommentService _service;

        public BugCommentsController(IBugCommentService service)
        {
            _service = service;
        }

        [HttpGet("bug/{bugId}")]
        public async Task<IActionResult> GetByBugId(int bugId)
        {
            var comments = await _service.GetCommentsByBugIdAsync(bugId);
            return Ok(comments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var comment = await _service.GetByIdAsync(id);
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBugCommentDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateBugCommentDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok();
        }
    }
}
