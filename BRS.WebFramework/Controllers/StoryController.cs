using BRS.BLL.DTOs.Stories;
using BRS.BLL.Interfaces;
using BRS.WebFramework;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace BRS.API.Controllers
{
    /// <summary> 
    /// Story Statuses endpoints. Possible values: 1_New, 2_In Progress, 3_Completed
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StoryController : BaseController
    {
        private readonly IStoryService _storyService;

        public StoryController(IStoryService storyService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _storyService = storyService;
        }

        // GET: api/story
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var stories = await _storyService.GetAllAsync();
            return LocalizedSuccess("StoriesRetrievedSuccess", stories);
        }

        // GET: api/story/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var story = await _storyService.GetByIdAsync(id);
            if (story == null)
                return LocalizedFailure("StoryNotFound");

            return LocalizedSuccess("StoryRetrievedSuccess", story);
        }

        // POST: api/story
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create(CreateStoryDto dto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidStoryData");

            var created = await _storyService.CreateAsync(dto);
            return LocalizedSuccess("StoryCreatedSuccess", created);
        }

        // PUT: api/story/{id}
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, CreateStoryDto dto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidStoryData");

            var updated = await _storyService.UpdateAsync(id, dto);
            if (!updated)
                return LocalizedFailure("StoryNotFound");

            return LocalizedSuccess("StoryUpdatedSuccess");
        }

        // PATCH: api/story/change-story-status
        [HttpPatch("change-story-status")]
        [Authorize(Policy = "AdminOrDeveloper")]
        public async Task<IActionResult> UpdateStoryStatus(StoryStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return LocalizedFailure("InvalidStoryData");

            var updated = await _storyService.UpdateStoryStatusAsync(dto);
            if (!updated)
                return LocalizedFailure("StoryStatusUpdateFailed");

            return LocalizedSuccess("StoryStatusUpdatedSuccess");
        }

        // DELETE: api/story/{id}
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _storyService.DeleteAsync(id);

            if (!result.Success)
                return LocalizedFailure("StoryDeletionFailed");

            return LocalizedSuccess("StoryDeletedSuccess");
        }

        // GET: api/story/project/{projectId}
        [HttpGet("project/{projectId:int}")]
        public async Task<IActionResult> GetStoriesByProjectId(int projectId)
        {
            var stories = await _storyService.GetStoriesByProjectIdAsync(projectId);
            return LocalizedSuccess("StoriesRetrievedByProjectSuccess", stories);
        }
    }
}
