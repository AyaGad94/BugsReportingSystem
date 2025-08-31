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

        // Fetch single comment with user only
        public async Task<BugComment?> GetByIdWithUserAsync(int id)
        {
            return await _context.BugComments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<BugComment?> GetByIdWithVotesAsync(int id)
        {
            return await _context.BugComments
                .Include(c => c.User)
                .Include(c => c.Votes)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        // Fetch all comments for a bug with user + votes + replies
        public async Task<IEnumerable<BugComment>> GetCommentsByBugIdAsync(int bugId)
        {
            return await _context.BugComments
                .Where(c => c.BugId == bugId && c.ParentCommentId == null)
                .Include(c => c.User)
                .Include(c => c.Votes)
                .Include(c => c.Replies).ThenInclude(r => r.User)
                .Include(c => c.Replies).ThenInclude(r => r.Votes)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}
