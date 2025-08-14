using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.Services.Tasks;
using BRS.BLL.DTOs.Tasks;

namespace BRS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/Task
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        // GET: api/Task/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // GET: api/tasks/story/2
        [HttpGet("story/{storyId}")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasksByStoryId(int storyId)
        {
            var tasks = await _taskService.GetTasksByStoryIdAsync(storyId);

            if (tasks == null || !tasks.Any())
            {
                return NotFound($"No tasks found for storyId {storyId}");
            }

            return Ok(tasks);
        }

        // POST: api/Task
        [HttpPost]
        public async Task<ActionResult<TaskDto>> Create(TaskCreateDto dto)
        {
            var newTask = await _taskService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
        }

        // PUT: api/Task/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            var updated = await _taskService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return Ok();
        }

        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}
