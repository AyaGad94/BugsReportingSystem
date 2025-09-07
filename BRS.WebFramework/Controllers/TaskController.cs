using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BRS.API.Controllers
{
    /// <summary>
    /// TaskStatuses Values:  1_To Do, 2_In Progress, 3_In Review,4_Done
    /// </summary>

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("Unable to get current user ID");
        }

        // GET: api/Task
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        // GET: api/Task/5
        [HttpGet("{id}")]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<TaskDto>> GetById(int id)
        {
            try
            {
                var task = await _taskService.GetByIdAsync(id);
                if (task == null)
                    return NotFound();

                return Ok(task);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        // GET: api/tasks/story/2
        [HttpGet("story/{storyId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TaskDto>>?> GetTasksByStoryId(int storyId)
        {
            var tasks = await _taskService.GetTasksByStoryIdAsync(storyId);

            //if (tasks == null || !tasks.Any())
            //{
            //    return (); ;//NotFound($"No tasks found for storyId {storyId}");
            //}

            return Ok(tasks);
        }

        // POST: api/Task
        [HttpPost]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<ActionResult<TaskDto>> Create(TaskCreateDto dto)
        { 
            try
            {
                var newTask = await _taskService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        // PUT: api/Task/5
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            var currentUserId = GetCurrentUserId();
            var updated = await _taskService.UpdateAsync(id, dto, currentUserId);
            if (!updated)
                return NotFound();

            return Ok();
        }

        [HttpPatch("change-task-status")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> UpdateTaskStatus(TaskStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var currentUserId = GetCurrentUserId();
            var updated = await _taskService.UpdateTaskStatusAsync(dto, currentUserId);
            if (!updated)
            {
                return BadRequest("Failed to update task status");
            }
       
            return Ok(new { message = "Task Status is Updated Successfully" });
        }

        [HttpPost("assign")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<ActionResult<TaskDto>> AssignTask(TaskAssignDto dto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var assignedTask = await _taskService.AssignTaskAsync(dto, currentUserId);
                return Ok(assignedTask);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/Task/unassign/{taskId}
        [HttpPost("unassign/{taskId}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<ActionResult<TaskDto>> UnassignTask(int taskId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var unassignedTask = await _taskService.UnassignTaskAsync(taskId, currentUserId);
                return Ok(unassignedTask);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = $"Task with ID {id} has been deleted successfully" });
        }
    }
}
