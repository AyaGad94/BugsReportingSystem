using BRS.DAL.Data;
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

        public async Task<IEnumerable<BugHistory>> GetByBugIdAsync(int bugId)
        {
            return await _context.BugHistories
                .Where(bh => bh.BugId == bugId)
                .Include(bh => bh.Bug)
                .Include(bh => bh.User)
                .ToListAsync();
        }
    }
}
