using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Bugs
{
    public class BugHistoryRepository : GenericRepository<BugHistory>, IBugHistoryRepository
    {
        private readonly BRSDbContext _context;

        public BugHistoryRepository(BRSDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BugHistory>> GetAllWithUserAsync()
        {
            return await _context.BugHistories
                .Include(b => b.ChangedByUser)
                .Include(b => b.CreatedByUser)
                .ToListAsync();
        }

        public async Task<BugHistory?> GetByIdWithUserAsync(int id)
        {
            return await _context.BugHistories
                .Include(b => b.ChangedByUser)
                .Include(b => b.CreatedByUser)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<BugHistory>> GetByBugIdAsync(int bugId)
        {
            return await _context.BugHistories
                .Where(b => b.BugId == bugId)
                .Include(b => b.ChangedByUser)
                .Include(b => b.CreatedByUser)
                .ToListAsync();
        }
    }
}
