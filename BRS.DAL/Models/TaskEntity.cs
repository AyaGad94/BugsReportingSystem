using System;
using BRS.DAL.Models;

namespace BRS.DAL.Models
{
    public class TaskEntity : BaseEntity
    {
        public int StoryId { get; set; }
        public Story Story { get; set; }

        public int ? UserId { get; set; }
        public User User { get; set; }

        public int PriorityId { get; set; }
        public Priority Priority { get; set; }

        public int StatusId { get; set; }
        public Taskstatus Status { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime DurationDate { get; set; }
        public int TenantId { get; set; }

        public Tenant Tenant { get; set; }
    }
}
