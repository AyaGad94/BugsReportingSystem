using BRS.BLL.DTOs.Project;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Reports;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : BaseController
    {
        private readonly IProjectService _projectService;
        private readonly PdfProjectReportService _pdfProjectReportService;
        public ProjectController(IProjectService projectService, PdfProjectReportService pdfProjectReportService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _projectService = projectService;
            _pdfProjectReportService = pdfProjectReportService;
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
                var currentUserId = GetCurrentUserId();
                var result = await _projectService.AddAsync(dto, currentUserId);
                return LocalizedResponse(result, "ProjectCreatedSuccess", "ProjectCreationFailed");
                //return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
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
            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedProject = await _projectService.UpdateAsync(projectDto, currentUserId);
                return LocalizedResponse(updatedProject, "ProjectUpdatedSuccess", "ProjectUpdateFailed");
                //if (!updatedProject)
                 //   return NotFound();

                //return Ok(new { message = "Project updated successfully" });
                //return Ok(updatedProject);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);
            return deleted ? LocalizedSuccess("ProjectDeletedSuccess") : LocalizedFailure("ProjectNotFound");
        }
        [HttpGet("export/projects")]
        public async Task<IActionResult> ExportProjectsReport()
        {
            var projects = await _projectService.GetAllAsync();
            var pdfBytes = _pdfProjectReportService.GenerateProjectsTablePdf(projects.ToList());
            return File(pdfBytes, "application/pdf", "ProjectsReport.pdf");
        }
    }
}
