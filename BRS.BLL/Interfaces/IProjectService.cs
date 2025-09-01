using BRS.BLL.DTOs.Project;

namespace BRS.BLL.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllAsync();
        Task<ProjectDto?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(ProjectDto projectDto, int userId); 
        Task<ProjectDto> AddAsync(CreateProjectDto createDto, int userId);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProjectDto>> GetProjectsForUserAsync(int userId);
    }
}
