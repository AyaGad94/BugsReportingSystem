using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.WebFramework;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System;
using System.Linq; 
using System.Security.Claims;
using System.Threading.Tasks;

namespace BRS.API.Controllers
{
    /// <summary>
    /// TaskStatuses Options: 1_To Do, 2_In Progress, 3_In Review, 4_Done
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : BaseController
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _taskService = taskService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;

            throw new UnauthorizedAccessException("Unable to get current user ID");
        }

        // GET: api/task
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return LocalizedSuccess("TasksRetrievedSuccess", tasks);
        }

        // GET: api/task/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var task = await _taskService.GetByIdAsync(id);
                if (task == null)
                    return LocalizedFailure("TaskNotFound");

                return LocalizedSuccess("TaskRetrievedSuccess", task);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        // GET: api/task/story/{storyId}
        [HttpGet("story/{storyId}")]

        //[Authorize]
        //public async Task<ActionResult<IEnumerable<TaskDto>>?> GetTasksByStoryId(int storyId)
        //{
            //var tasks = await _taskService.GetTasksByStoryIdAsync(storyId);

            //if (tasks == null || !tasks.Any())
            //{
            //    return (); ;//NotFound($"No tasks found for storyId {storyId}");
            //}

        public async Task<IActionResult> GetTasksByStoryId(int storyId)
        {
            var tasks = await _taskService.GetTasksByStoryIdAsync(storyId);

            if (tasks == null || !tasks.Any())
                return LocalizedFailure("NoTasksForStory");

            return LocalizedSuccess("TasksRetrievedByStorySuccess", tasks);
        }

        // POST: api/task
        [HttpPost]
        [Authorize(Policy = "AdminOrDeveloper")]
      public async Task<IActionResult> Create(TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidTaskData");

            try
            {
                var newTask = await _taskService.CreateAsync(dto);
                return LocalizedSuccess("TaskCreatedSuccess", newTask);
            }
            catch (ArgumentException)
            {
                return LocalizedFailure("OnlyDevelopersCanBeAssigned");
            }
        }

        // PUT: api/task/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
        {
            var currentUserId = GetCurrentUserId();
            var updated = await _taskService.UpdateAsync(id, dto, currentUserId);
            if (!updated)
                return LocalizedFailure("TaskNotFound");

            return LocalizedSuccess("TaskUpdatedSuccess");
        }

        // PATCH: api/task/change-task-status
        [HttpPatch("change-task-status")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> UpdateTaskStatus(TaskStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidTaskData");

            var currentUserId = GetCurrentUserId();
            var updated = await _taskService.UpdateTaskStatusAsync(dto, currentUserId);
            if (!updated)
                return LocalizedFailure("TaskStatusUpdateFailed");

            return LocalizedSuccess("TaskStatusUpdatedSuccess");
        }

        // POST: api/task/assign
        [HttpPost("assign")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> AssignTask(TaskAssignDto dto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var assignedTask = await _taskService.AssignTaskAsync(dto, currentUserId);
                return LocalizedSuccess("TaskAssignedSuccess", assignedTask);
            }
            catch (ArgumentException)
            {
                return LocalizedFailure("TaskAssignmentFailed");
            }
        }

        // POST: api/task/unassign/{taskId}
        [HttpPost("unassign/{taskId}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> UnassignTask(int taskId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var unassignedTask = await _taskService.UnassignTaskAsync(taskId, currentUserId);
                return LocalizedSuccess("TaskUnassignedSuccess", unassignedTask);
            }
            catch (ArgumentException)
            {
                return LocalizedFailure("TaskUnassignmentFailed");
            }
        }

        // DELETE: api/task/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted)
                return LocalizedFailure("TaskNotFound");

            return LocalizedSuccess("TaskDeletedSuccess");
        }
    }
}
