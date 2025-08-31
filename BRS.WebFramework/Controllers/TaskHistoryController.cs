using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskHistoryController : ControllerBase
    {
        private readonly ITaskHistoryService _taskHistoryService;

        public TaskHistoryController(ITaskHistoryService taskHistoryService)
        {
            _taskHistoryService = taskHistoryService;
        }

        [HttpGet("task-history/{taskId}")]
        public async Task<ActionResult<IEnumerable<TaskHistoryDto>>> GetTaskHistory(int taskId)
        {
            var taskHistory = await _taskHistoryService.GetTaskHistoryAsync(taskId);

            if (taskHistory == null || !taskHistory.Any())
            {
                return Ok(new List<TaskHistoryDto>()); 
            }

            return Ok(taskHistory);
        }
    }
}
