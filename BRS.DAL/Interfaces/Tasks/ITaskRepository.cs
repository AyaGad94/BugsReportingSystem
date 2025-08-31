using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Tasks
{
    public interface ITaskRepository : IGenericRepository<TaskEntity>
    {
        Task<IEnumerable<TaskEntity>> GetTasksByStoryIdAsync(int storyId);
        Task<IEnumerable<TaskEntity>> GetAllWithDetailsAsync();
        Task<TaskEntity?> GetByIdWithDetailsAsync(int id);
        Task<string> GetTaskStatusNameAsync(int id);
        Task<string> GetPriorityNameAsync(int id);
    }
}
