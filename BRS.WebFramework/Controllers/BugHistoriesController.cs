using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BugHistoriesController : BaseController
    {
        private readonly IBugHistoryService _service;

        public BugHistoriesController(IBugHistoryService service, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var histories = await _service.GetAllAsync();
            return LocalizedResponse(histories, "BugHistoriesFetchedSuccess", "BugHistoriesNotFound");
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return LocalizedResponse(result, "BugHistoryFetchedSuccess", "BugHistoryNotFound");
        }

       
        [HttpGet("ByBug/{bugId}")]
        public async Task<IActionResult> GetByBugId(int bugId)
        {
            var result = await _service.GetByBugIdAsync(bugId);

            if (result == null || !result.Any())
            {
                return Ok(new
                {
                    data = Array.Empty<object>(),
                    message = _localizer["BugHistoriesNotFound"].Value
                });
            }

            return Ok(new
            {
                data = result,
                message = _localizer["BugHistoriesFetchedSuccess"].Value
            });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Create([FromBody] BugHistoryDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return LocalizedResponse(result, "BugHistoryCreatedSuccess", "BugHistoryCreationFailed");
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Update(int id, [FromBody] BugHistoryDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return LocalizedResponse(result, "BugHistoryUpdatedSuccess", "BugHistoryUpdateFailed");
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrTester")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success
                ? LocalizedSuccess("BugHistoryDeletedSuccess")
                : LocalizedFailure("BugHistoryNotFound");
        }
    }
}
