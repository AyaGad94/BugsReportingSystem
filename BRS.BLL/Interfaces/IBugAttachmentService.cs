using BRS.BLL.DTOs.Bugs;

namespace BRS.BLL.Interfaces
{
    public interface IBugAttachmentService
    {
        Task<IEnumerable<BugAttachmentDto>> GetAllAsync();
        Task<BugAttachmentDto> GetByIdAsync(int id);
        Task<IEnumerable<BugAttachmentDto>> GetByBugIdAsync(int bugId);
        Task<BugAttachmentDto> AddAsync(BugAttachmentDto dto);
        Task<BugAttachmentDto> UpdateAsync(BugAttachmentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
