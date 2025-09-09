using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskHistoryController : ControllerBase
    {
        private readonly ITaskHistoryService _taskHistoryService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public TaskHistoryController(
            ITaskHistoryService taskHistoryService,
            IStringLocalizer<SharedResource> localizer)
        {
            _taskHistoryService = taskHistoryService;
            _localizer = localizer;
        }

        [HttpGet("task-history/{taskId}")]
        public async Task<ActionResult<IEnumerable<TaskHistoryDto>>> GetTaskHistory(int taskId)
        {
            var taskHistory = await _taskHistoryService.GetTaskHistoryAsync(taskId);

            if (taskHistory == null || !taskHistory.Any())
            {
                return NotFound(new
                {
                    message = _localizer["TaskHistoryNotFound"],
                    taskId = taskId
                });
            }

            return Ok(new
            {
                message = _localizer["TaskHistoryRetrieved"],
                data = taskHistory
            });
        }
    }
}
