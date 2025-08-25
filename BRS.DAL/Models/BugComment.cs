using System;
using BRS.DAL.Models;

namespace BRS.DAL.Models
{
    public class BugComment : BaseEntity
    {
        public int Id { get; set; }  // comment_id (PK)
        public int BugId { get; set; }   // FK to Bug
        public int UserId { get; set; }  // FK to User
        public string Content { get; set; } = string.Empty;

        // Navigation properties
        public Bug Bug { get; set; }
        public User User { get; set; }
    }
}
