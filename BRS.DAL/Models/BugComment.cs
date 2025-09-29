using System;
using BRS.DAL.Models;

namespace BRS.DAL.Models
{
    public class BugComment : BaseEntity
    {
        //public int Id { get; set; }  
        public int BugId { get; set; } 
        public int UserId { get; set; }  
        public string Content { get; set; } = string.Empty;
        public int? ParentCommentId { get; set; }  // null = top-level comment
        public BugComment ParentComment { get; set; }
        public User User { get; set; }
        public Bug Bug { get; set; }

        public virtual User? CreatedByUser { get; set; } // #AA

        public ICollection<BugComment> Replies { get; set; } = new List<BugComment>();
        public ICollection<BugCommentVote> Votes { get; set; } = new List<BugCommentVote>();
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }

    }
}
