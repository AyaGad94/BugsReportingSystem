using BRS.DAL.Data;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Bugs
{
    public class BugCommentVoteRepository : GenericRepository<BugCommentVote>, IBugCommentVoteRepository
    {
        private readonly BRSDbContext _context;

        public BugCommentVoteRepository(BRSDbContext context) : base(context)
        {
            _context = context;
        }

        // Example: check if a user already voted
        public async Task<BugCommentVote?> GetVoteAsync(int commentId, int userId)
        {
            return await _context.BugCommentVotes
                .FirstOrDefaultAsync(v => v.BugCommentId == commentId && v.UserId == userId);
        }
        public async Task<BugCommentVote?> GetUserVoteAsync(int commentId, int userId)
        {
            return await _context.BugCommentVotes
                .FirstOrDefaultAsync(v => v.BugCommentId == commentId && v.UserId == userId);
        }
    }
}
