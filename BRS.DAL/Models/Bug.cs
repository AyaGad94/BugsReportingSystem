using System;

namespace BRS.DAL.Models
{
    public class Bug : BaseEntity
    {
        public int? StoryId { get; set; }
        public Story Story { get; set; }
       public int? ProjectId { get; set; }   
        public Project? Project { get; set; }
        public int ReportedBy { get; set; }
        public int? AssignedTo { get; set; }
        public int StatusId { get; set; }
        public int SeverityId { get; set; }
        public int PriorityId { get; set; }
        public string ExpectedResult { get; set; }
        public string ActualResult { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; private set; } = false;
        public User ReportedByUser { get; set; }
        public User AssignedToUser { get; set; }
        public BugsStatus? Status { get; set; }
        public BugsSeverity Severity { get; set; }
        public Priority Priority { get; set; }
        public ICollection<BugComment> BugComments { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }

    }
}
