using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugRepository : IGenericRepository<Bug>
    {
        Task<Bug> GetBugWithDetailsAsync(int id);
        Task<IEnumerable<Bug>> GetAllBugsWithDetailsAsync();
        void Update(Bug bug);
        void Delete(Bug bug);
        Task<IEnumerable<Bug>> FindByStoryIdAsync(int storyId);
    }
}
