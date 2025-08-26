using BRS.DAL.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Stories
{
    public interface IStoryRepository : IGenericRepository<Story>
    {
        Task<IEnumerable<Story>> GetAllWithDetailsAsync();
        Task<Story?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Story>> GetStoriesByProjectIdAsync(int projectId);
    }
}
