using System;
using System.Collections.Generic;

namespace BRS.DAL.Models
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; }
        public string SubscriptionStatus { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<User> Users { get; set; }
        public ICollection<Project> Projects { get; set; }
        //public ICollection<Task> Tasks { get; set; }
        public ICollection<Bug> Bugs { get; set; }
        public ICollection<BugComment> BugComments { get; set; } = new List<BugComment>();
        public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();



    }
}
