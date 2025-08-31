using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IBugHistoryService
    {
        Task<IEnumerable<BugHistoryDto>> GetAllAsync();
        Task<BugHistoryDto?> GetByIdAsync(int id);
        Task<IEnumerable<BugHistoryDto>> GetByBugIdAsync(int bugId);
        Task<BugHistoryDto> CreateAsync(BugHistoryDto dto);
        Task<BugHistoryDto?> UpdateAsync(int id, BugHistoryDto dto);
        Task<bool> DeleteAsync(int id);
      
    }
}
