using BRS.DAL.Models;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Bugs
{
    public interface IBugStatusRepository : IGenericRepository<BugsStatus>
    {
        Task<BugsStatus> GetByNameAsync(string name);
    }
}
