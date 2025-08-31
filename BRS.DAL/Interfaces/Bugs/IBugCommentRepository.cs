using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugCommentRepository : IGenericRepository<BugComment>
    {
        Task<IEnumerable<BugComment>> GetCommentsByBugIdAsync(int bugId);

        Task<BugComment?> GetByIdWithUserAsync(int id);
        Task<BugComment?> GetByIdWithVotesAsync(int id);

    }
}
