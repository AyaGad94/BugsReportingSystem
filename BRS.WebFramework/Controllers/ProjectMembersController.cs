using BRS.BLL.DTOs.ProjectMember;
using BRS.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectMembersController : ControllerBase
    {
        private readonly IProjectMemberService _projectMemberService;

        public ProjectMembersController(IProjectMemberService projectMemberService)
        {
            _projectMemberService = projectMemberService;
        }

        // GET: api/ProjectMembers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _projectMemberService.GetAllMembersAsync();
            return Ok(members);
        }

        // GET: api/ProjectMembers/{projectId}/users
        [HttpGet("{projectId}/users")]
        public async Task<IActionResult> GetUsersByProject(int projectId)
        {
            var users = await _projectMemberService.GetUsersByProjectIdAsync(projectId);
            return Ok(users);
        }

        [HttpPost("assign")]
        public async Task<IActionResult> Assign(ProjectMemberAssignDto dto)
        {
            var result = await _projectMemberService.AssignByNamesAsync(dto);
            return Ok(result);
        }

        // DELETE: api/ProjectMembers/{projectId}/{userId}
        [HttpDelete("{projectId}/{userId}")]
        public async Task<IActionResult> Remove(int projectId, int userId)
        {
            await _projectMemberService.RemoveAsync(projectId, userId);
            return Ok(new { message = "User removed successfully" });
        }
    }
}
