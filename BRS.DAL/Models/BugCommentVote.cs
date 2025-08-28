using System;

namespace BRS.DAL.Models
{
    public class BugCommentVote : BaseEntity
    {
        public int BugCommentId { get; set; }
        public BugComment BugComment { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public bool IsUpvote { get; set; }

    }
}
