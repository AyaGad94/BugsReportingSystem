using BRS.DAL.Data;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Bugs
{
    public class BugRepository : GenericRepository<Bug>, IBugRepository
    {
        private readonly BRSDbContext _context;

        public BugRepository(BRSDbContext context) : base(context)
        {
            _context = context;
        }
        public void Update(Bug bug)
        {
            _context.Bugs.Update(bug);
        }

        public void Delete(Bug bug)
        {
            _context.Bugs.Remove(bug);
        }
        public async Task<Bug> GetBugWithDetailsAsync(int id)
        {
            return await _context.Bugs
                .Include(b => b.Story)
                .Include(b => b.ReportedByUser)
                .Include(b => b.AssignedToUser)
                .Include(b => b.Status)
                .Include(b => b.Severity)
                .Include(b => b.Priority)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Bug>> GetAllBugsWithDetailsAsync()
        {
            return await _context.Bugs
                .Include(b => b.Story)
                .Include(b => b.ReportedByUser)
                .Include(b => b.AssignedToUser)
                .Include(b => b.Status)
                .Include(b => b.Severity)
                .Include(b => b.Priority)
                .ToListAsync();
        }
        public async Task<IEnumerable<Bug>> GetBugsByStoryIdAsync(int storyId)
        {
            return await _context.Bugs
                .Include(b => b.Story)
                .Include(b => b.ReportedByUser)
                .Include(b => b.AssignedToUser)
                .Include(b => b.Status)
                .Include(b => b.Severity)
                .Include(b => b.Priority)
                .Where(b => b.StoryId == storyId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Bug>> FindByStoryIdAsync(int storyId)
        {
            return await _context.Bugs
                .Where(b => b.StoryId == storyId && !b.IsDeleted)
                .ToListAsync();
        }
    }
}
