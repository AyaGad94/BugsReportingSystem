using BRS.DAL.Data;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Models;
using BRS.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Stories
{
    public class StoryRepository : GenericRepositoryNoBase<Story>, IStoryRepository
    {
        public StoryRepository(AppDbContext context) : base(context)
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
    }
}
