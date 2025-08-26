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
    public class BugCommentRepository : GenericRepository<BugComment>, IBugCommentRepository
    {
        private readonly BRSDbContext _context;

        public BugCommentRepository(BRSDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BugComment>> GetCommentsByBugIdAsync(int bugId)
        {
            return await _context.BugComments
                                 .Where(c => c.BugId == bugId)
                                 .Include(c => c.User) // if you want user info
                                 .ToListAsync();
        }
    }
}
