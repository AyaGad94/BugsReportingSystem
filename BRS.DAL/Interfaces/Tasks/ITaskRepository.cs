using System.Threading.Tasks;
using System.Collections.Generic;
using BRS.DAL.Models;

namespace BRS.DAL.Interfaces.Tasks
{
    public interface ITaskRepository : IGenericRepository<TaskEntity>
    {
        Task<IEnumerable<TaskEntity>> GetAllWithDetailsAsync();
        Task<TaskEntity> GetByIdWithDetailsAsync(int id);
    }
}
