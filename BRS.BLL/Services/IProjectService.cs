using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.DAL.Models;

namespace BRS.BLL.Services
{
    public interface IProjectService
    {
       
        Task<IEnumerable<ProjectReadDto>> GetAllAsync();

        Task<ProjectReadDto?> GetById(int id);
        Task<ProjectReadDto> Create(ProjectCreateDto projectCreateDto);
  
        Task<bool> Update(int id, ProjectUpdateDto dto);
        Task<bool> Delete(int id);
      
        Task<IEnumerable<ProjectStatusReadDto>> GetAllStatusesWithProjectsAsync();
       
    }
}
