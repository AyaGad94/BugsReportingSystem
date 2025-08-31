using BRS.DAL.Interfaces.Tasks;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BRS.DAL.Repositories.Tasks
{
    public class TaskRepository : GenericRepository<TaskEntity>, ITaskRepository
    {
        public TaskRepository(Data.BRSDbContext context) : base(context) { }

        public async Task<IEnumerable<TaskEntity>> GetAllWithDetailsAsync()
        {
            return await _context.Tasks
                .Include(t => t.Story)
                .Include(t => t.User)
                .Include(t => t.Priority)
                //.Include(t => t.ProjectStatus)
                .ToListAsync();
        }

        public async Task<TaskEntity> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.Story)
                .Include(t => t.User)
                .Include(t => t.Priority)
                .Include(t => t.StatusId)
                .FirstOrDefaultAsync(t => t.Id == id);
        }


        public async Task<IEnumerable<TaskEntity>> GetTasksByStoryIdAsync(int storyId)
        {
            return await _context.Tasks
                                 .Where(t => t.StoryId == storyId)
                                 .ToListAsync();
        }
        public async Task<string> GetTaskStatusNameAsync(int id)
        {
            var taskstatus = await _context.TaskStatuses
                                     .FirstOrDefaultAsync(t => t.Id == id);
            return taskstatus?.Name ?? "Unknown";
        }

        public async Task<string> GetPriorityNameAsync(int id)
        {
            var taskpriority = await _context.Priorities
                                     .FirstOrDefaultAsync(t => t.Id == id);
            return taskpriority?.Name ?? "Unknown";
        }
    }
}
