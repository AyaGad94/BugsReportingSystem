using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectMember;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IProjectMemberService
    {
        Task<ProjectMemberDto> AssignUserAsync(ProjectMemberDto dto);
        Task<ProjectMemberUserDto> AssignByNamesAsync(ProjectMemberAssignDto dto);
        Task RemoveAsync(int projectId, int userId);
        Task<List<ProjectMemberDto>> GetMembersAsync(int projectId);
        Task<List<ProjectMemberDto>> GetAllMembersAsync();
        Task<IEnumerable<ProjectMemberUserDto>> GetUsersByProjectIdAsync(int projectId);
    }
}
