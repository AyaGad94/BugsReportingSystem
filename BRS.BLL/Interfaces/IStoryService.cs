using BRS.BLL.DTOs.Stories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IStoryService
    {
        Task<IEnumerable<StoryDto>> GetAllAsync();
        Task<StoryDto?> GetByIdAsync(int id);
        Task<StoryDto> CreateAsync(CreateStoryDto dto);
        Task<bool> UpdateAsync(int id, CreateStoryDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
        Task<IEnumerable<StoryDto>> GetStoriesByProjectIdAsync(int projectId);

        Task<bool> UpdateStoryStatusAsync(StoryStatusUpdateDto dto);
    }
}
