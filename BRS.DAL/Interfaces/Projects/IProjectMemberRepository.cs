using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Projects
{
    public interface IProjectMemberRepository : IGenericRepository<ProjectMember>
    {
        Task<bool> ExistsAsync(int projectId, int userId);
        Task<ProjectMember?> GetByProjectAndUserAsync(int projectId, int userId);
        Task<ProjectMember?> GetByIdWithNamesAsync(int id);
        Task<List<User>> GetUsersByProjectAsync(int projectId);
        Task<IEnumerable<User>> GetUsersByProjectIdAsync(int projectId);
        Task<List<Project>> GetProjectsByUserAsync(int userId);
        Task<ProjectMember> GetWithDetailsAsync(int id);
        Task<ProjectMember?> GetAsync(int id);
    }
}
