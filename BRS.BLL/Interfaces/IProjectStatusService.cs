using BRS.BLL.DTOs.ProjectStatus;
namespace BRS.BLL.Interfaces
{
    public interface IProjectStatusService
    {
        Task<IEnumerable<ProjectStatusDto>> GetAllAsync();
        Task<ProjectStatusDto?> GetByIdAsync(int id);
        Task<ProjectStatusDto> AddAsync(ProjectStatusDto dto);
        Task<ProjectStatusDto?> UpdateAsync(ProjectStatusDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
