using BRS.BLL.DTOs.ProjectMember;
using BRS.BLL.Services.Projects;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BRS.API.Controllers
{
    [ApiController]
    [Route("api/projects/members")]
    public class ProjectMembersController : ControllerBase
    {
        private readonly IProjectMemberService _service;
        public ProjectMembersController(IProjectMemberService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAllMembers([FromQuery] int? projectId = null)
        {
            if (projectId.HasValue)
            {
                var members = await _service.GetMembersAsync(projectId.Value);
                return Ok(members);
            }
            else
            {
                var members = await _service.GetAllMembersAsync();
                return Ok(members);
            }
        }
       
        [HttpPost]
        public async Task<IActionResult> AssignByNames([FromBody] ProjectMemberAssignDto dto)
        {
            try
            {
                await _service.AssignByNamesAsync(dto);
                return Ok(new { message = $"User '{dto.Username}' assigned to project '{dto.ProjectName}' successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpGet("{projectId:int}")]
        public async Task<IActionResult> GetMembers(int projectId)
        {
            var members = await _service.GetMembersAsync(projectId);
            return Ok(members);
        }

        
        [HttpDelete("{projectId:int}/{userId:int}")]
        public async Task<IActionResult> Remove(int projectId, int userId)
        {
            await _service.RemoveAsync(projectId, userId);
            return NoContent();
        }
    }
}
