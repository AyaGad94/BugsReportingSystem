using BRS.DAL.Data;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Models;
using BRS.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Stories
{
    public class StoryRepository : GenericRepository<Story>, IStoryRepository
    {
        public StoryRepository(Data.BRSDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<Story>> GetAllWithDetailsAsync()
        {
            return await _dbSet.Include(s => s.Project)
                               .Include(s => s.Status)
                               .ToListAsync();
        }

        public async Task<Story?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet.Include(s => s.Project)
                               .Include(s => s.Status)
                               .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<IEnumerable<Story>> GetStoriesByProjectIdAsync(int projectId)
        {
            return await _context.Stories
                                 .Where(s => s.ProjectId == projectId)
                                 .ToListAsync();
        }
    }
}
