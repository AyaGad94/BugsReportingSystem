using BRS.BLL.DTOs.Project;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : BaseController
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _projectService = projectService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllAsync();
            return LocalizedResponse(projects, "ProjectsFetchedSuccess", "ProjectsNotFound");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            return LocalizedResponse(project, "ProjectFetchedSuccess", "ProjectNotFound");
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetProjectsForUser(int userId)
        {
            var projects = await _projectService.GetProjectsForUserAsync(userId);
            return LocalizedResponse(projects, "ProjectsFetchedSuccess", "ProjectsNotFound");
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
        {
            try
            {
                var result = await _projectService.AddAsync(dto);
                return LocalizedResponse(result, "ProjectCreatedSuccess", "ProjectCreationFailed");
            }
            catch (Exception)
            {
                return LocalizedFailure("ProjectCreationFailed");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectDto projectDto)
        {
            if (id != projectDto.Id)
                return LocalizedFailure("ProjectIdMismatch");

            var updatedProject = await _projectService.UpdateAsync(projectDto);
            return LocalizedResponse(updatedProject, "ProjectUpdatedSuccess", "ProjectUpdateFailed");
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);
            return deleted
                ? LocalizedSuccess("ProjectDeletedSuccess")
                : LocalizedFailure("ProjectNotFound");
        }
    }
}
