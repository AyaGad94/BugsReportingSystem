using BRS.BLL.DTOs.Project;
using BRS.BLL.Interfaces;
using BRS.BLL.Interfaces.Projects;
using Microsoft.AspNetCore.Mvc;

namespace BRS.WebFramework.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _projectService.GetAllAsync();
            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
                return NotFound();

            return Ok(project);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetProjectsForUser(int userId)
        {
            var projects = await _projectService.GetProjectsForUserAsync(userId);
            return Ok(projects);
        }

        [HttpPost]

        public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
        {
            var result = await _projectService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectDto projectDto)
        {
            if (id != projectDto.Id)
                return BadRequest("Project ID mismatch.");

            var updatedProject = await _projectService.UpdateAsync(projectDto);
            if (updatedProject == null)
                return NotFound();

            return Ok(updatedProject);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _projectService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}
