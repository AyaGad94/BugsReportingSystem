using BRS.DAL.Data;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BRS.DAL.Repositories.Bugs
{
    public class BugAttachmentRepository : GenericRepository<BugAttachment>, IBugAttachmentRepository
    {
        private readonly BRSDbContext _context;

        public BugAttachmentRepository(BRSDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BugAttachment>> GetByBugIdAsync(int bugId)
        {
            return await _context.BugAttachments
                                 .Where(a => a.BugId == bugId)
                                 .ToListAsync();
        }
    }
}
