using BRS.BLL.DTOs.Project;

namespace BRS.BLL.Interfaces.Projects
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectDto>> GetAllAsync();
        Task<ProjectDto?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(ProjectDto projectDto); 
        Task<ProjectDto> AddAsync(CreateProjectDto createDto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProjectDto>> GetProjectsForUserAsync(int userId);

    }
}
