using BRS.BLL.DTOs.ProjectMember;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Projects
{
    public interface IProjectMemberService
    {
        Task AssignByNamesAsync(ProjectMemberAssignDto dto);
        Task RemoveAsync(int projectId, int userId);
        Task<List<ProjectMemberDto>> GetMembersAsync(int projectId);
        Task<List<ProjectMemberDto>> GetAllMembersAsync();
    }
}
