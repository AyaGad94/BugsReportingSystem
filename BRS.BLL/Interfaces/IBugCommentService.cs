using BRS.BLL.DTOs.Bugs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IBugCommentService
    {
        Task<IEnumerable<BugCommentDto>> GetCommentsByBugIdAsync(int bugId);
        Task<BugCommentDto?> GetByIdAsync(int id);
        Task<BugCommentDto> CreateAsync(CreateBugCommentDto dto);
        Task<bool> UpdateAsync(int id, CreateBugCommentDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<BugCommentDto>> GetThreadedCommentsByBugIdAsync(int bugId);
        Task<bool> VoteAsync(int commentId, int userId, bool isUpvote);
        Task<int> GetUpvotesAsync(int commentId);
        Task<int> GetDownvotesAsync(int commentId);

    }
}
