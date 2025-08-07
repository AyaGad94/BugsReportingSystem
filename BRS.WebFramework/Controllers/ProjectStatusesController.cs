using Microsoft.AspNetCore.Mvc;
using BRS.BLL.Interfaces.Projects;
using BRS.BLL.DTOs.ProjectStatus;

namespace BRS.WebFramework.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectStatusesController : ControllerBase
    {
        private readonly IProjectStatusService _projectStatusService;

        public ProjectStatusesController(IProjectStatusService projectStatusService)
        {
            _projectStatusService = projectStatusService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var statuses = await _projectStatusService.GetAllAsync();
            return Ok(statuses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var status = await _projectStatusService.GetByIdAsync(id);
            if (status == null)
                return NotFound();
            return Ok(status);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProjectStatusDto dto)
        {
            var created = await _projectStatusService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProjectStatusDto dto)
        {
            dto.Id = id;
            var updated = await _projectStatusService.UpdateAsync(dto);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _projectStatusService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return Ok();
        }
    }
}
