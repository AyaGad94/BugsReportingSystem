using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Tasks
{
    public interface ITaskHistoryRepository : IGenericRepository<TaskHistory>
    {
        Task<IEnumerable<TaskHistory>> GetAllWithDetailsAsync();
        Task<IEnumerable<TaskHistory>> GetTaskHistoryByTaskIdAsync(int taskId);
        Task<IEnumerable<TaskHistory>> GetTaskHistoryWithDetailsAsync(int taskId);
    }
}
