using BRS.BLL.DTOs.Bugs;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public interface IBugService
    {
        Task<BugDto> CreateAsync(int projectId, BugCreateDto dto, int userId);
        Task<BugDto> UpdateAsync(int bugId, BugUpdateDto dto);
        Task<BugDto> GetByIdAsync(int bugId);
        Task<IEnumerable<BugDto>> GetAllAsync();
        Task<bool> DeleteAsync(int bugId);
        Task<IEnumerable<BugDto>> GetByStoryIdAsync(int storyId);
    }
}