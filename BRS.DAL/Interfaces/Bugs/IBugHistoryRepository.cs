using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces
{
    public interface IBugHistoryRepository : IGenericRepository<BugHistory>
    {
        Task<IEnumerable<BugHistory>> GetAllWithUserAsync();
        Task<BugHistory?> GetByIdWithUserAsync(int id);
        Task<IEnumerable<BugHistory>> GetByBugIdAsync(int bugId);
    }
}
