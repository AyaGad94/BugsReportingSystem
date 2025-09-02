using BRS.BLL.DTOs.Stories;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BRS.API.Controllers
{

    /// <summary>
    /// Story Statuses endpoints. Possible values: 1_New, 2_In Progress, 3_Completed
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StoryController : ControllerBase
    {
        private readonly IStoryService _storyService;

        public StoryController(IStoryService storyService)
        {
            _storyService = storyService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _storyService.GetAllAsync());
        }

        //[HttpGet("{id:int}")]
        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var story = await _storyService.GetByIdAsync(id);
            if (story == null) return NotFound();
            return Ok(story);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(CreateStoryDto dto)
        {
            var created = await _storyService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, CreateStoryDto dto)
        {
            var updated = await _storyService.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return Ok(new { message = $"Story with ID {id} has been updated successfully" });
        }

        [HttpPatch("change-story-status")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> UpdateStoryStatus(StoryStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _storyService.UpdateStoryStatusAsync(dto);
            if (!updated)
            {
                return BadRequest("Failed to update task status");
            }

            return Ok(new { message = "Story Status is Updated Successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _storyService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = $"Story with ID {id} has been deleted successfully" });
        }
        [HttpGet("project/{projectId:int}")]
        public async Task<IActionResult> GetStoriesByProjectId(int projectId)
        {
            var stories = await _storyService.GetStoriesByProjectIdAsync(projectId);
            return Ok(stories);
        }
    }
}
