using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugHistoryRepository : IGenericRepository<BugHistory>
    {
        Task<IEnumerable<BugHistory>> GetByBugIdAsync(int bugId);
    }
}
