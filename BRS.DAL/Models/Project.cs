using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS.DAL.Models
{
    public class Project : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int ProjectStatusId { get; set; }
        public virtual User? CreatedByUser { get; set; }
        public virtual User? UpdatedByUser { get; set; }
        public ProjectStatus ProjectStatus { get; set; } = null!;
        public ICollection<Story> Stories { get; set; } = new List<Story>();
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }
    }
}
