
using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.BLL.Services;
using BRS.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly IMapper _mapper;

        public ProjectsController(IProjectService projectService, IMapper mapper)
        {
            _projectService = projectService;
            _mapper = mapper;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetAllStatusesWithProjects()
        {
            var result = await _projectService.GetAllStatusesWithProjectsAsync();
            return Ok(result);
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
            var project = await _projectService.GetById(id);
            if (project == null)
                return NotFound();
            return Ok(project);
        }

        [HttpPost]
        //public async Task<IActionResult> Create([FromBody] ProjectCreateDto dto)
        //{
        //    dto.CreatedBy = "System";

        //    var createdProject = await _projectService.Create(dto);
        //    if (createdProject == null)
        //        return BadRequest();

        //    return Ok(new { message = "Project created successfully." });
        //}
        public async Task<IActionResult> CreateProject([FromBody] ProjectCreateDto projectCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdProject = await _projectService.Create(projectCreateDto);
            return CreatedAtAction(nameof(GetById), new { id = createdProject.Id }, createdProject);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectUpdateDto dto)
        {
            dto.UpdatedBy = "System";
            dto.UpdatedDate = DateTime.UtcNow;

            var result = await _projectService.Update(id, dto);
            if (!result)
                return NotFound();

            return Ok(new { message = "Project updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _projectService.Delete(id);
            if (!result)
                return NotFound();

            return Ok(new { message = "Project deleted successfully." });
        }
    }
}
