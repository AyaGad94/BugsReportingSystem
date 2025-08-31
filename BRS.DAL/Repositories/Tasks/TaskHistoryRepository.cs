using BRS.DAL.Data;
using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Tasks
{
    public class TaskHistoryRepository : GenericRepository<TaskHistory>, ITaskHistoryRepository
    {
        public TaskHistoryRepository(BRSDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<TaskHistory>> GetTaskHistoryByTaskIdAsync(int taskId)
        {
            return await _context.Set<TaskHistory>()
                .Where(th => th.TaskId == taskId)
                .OrderByDescending(th => th.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<TaskHistory>> GetTaskHistoryWithDetailsAsync(int taskId)
        {
            return await _context.Set<TaskHistory>()
                .Include(th => th.Task)
                .Include(th => th.OldUser)
                .Include(th => th.NewUser)
                .Include(th => th.ActionByUser)
                .Where(th => th.TaskId == taskId)
                .OrderByDescending(th => th.CreatedAt)
                .ToListAsync();
        }
        public async Task<IEnumerable<TaskHistory>> GetAllWithDetailsAsync()
        {
            return await _context.Set<TaskHistory>()
                .Include(th => th.Task)
                .Include(th => th.OldUser)
                .Include(th => th.NewUser)
                .Include(th => th.ActionByUser)
                .OrderByDescending(th => th.CreatedAt)
                .ToListAsync();
        }
    }
}
