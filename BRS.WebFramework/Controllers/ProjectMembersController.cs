using BRS.BLL.DTOs.ProjectMember;
using BRS.BLL.Interfaces;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectMembersController : BaseController
    {
        private readonly IProjectMemberService _projectMemberService;

        public ProjectMembersController(IProjectMemberService projectMemberService, IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _projectMemberService = projectMemberService;
        }

        // GET: api/ProjectMembers
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAll()
        {
            var members = await _projectMemberService.GetAllMembersAsync();
            return LocalizedResponse(members, "ProjectMembersFetchedSuccess", "ProjectMembersNotFound");
        }

        // GET: api/ProjectMembers/{projectId}/users
        [HttpGet("{projectId}/users")]
        public async Task<IActionResult> GetUsersByProject(int projectId)
        {
            var users = await _projectMemberService.GetUsersByProjectIdAsync(projectId);
            return LocalizedResponse(users, "UsersFetchedForProjectSuccess", "UsersNotFoundForProject");
        }

        [HttpPost("assign")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Assign(ProjectMemberAssignDto dto)
        {
            var result = await _projectMemberService.AssignByNamesAsync(dto);
            return LocalizedResponse(result, "UserAssignedToProjectSuccess", "UserAssignmentFailed");
        }

        // DELETE: api/ProjectMembers/{projectId}/{userId}
        [HttpDelete("{projectId}/{userId}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Remove(int projectId, int userId)
        {
            await _projectMemberService.RemoveAsync(projectId, userId);
            return LocalizedSuccess("UserRemovedFromProjectSuccess");
        }
    }
}
