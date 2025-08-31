using BRS.DAL.Models;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugCommentVoteRepository : IGenericRepository<BugCommentVote>
    {
        Task<BugCommentVote?> GetVoteAsync(int commentId, int userId);
        Task<BugCommentVote?> GetUserVoteAsync(int commentId, int userId);
    }
}
