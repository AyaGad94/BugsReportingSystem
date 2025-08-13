using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS.DAL.Models
{
    public class Project : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public int ProjectStatusId { get; set; }
        public ProjectStatus ProjectStatus { get; set; } = null!;
        public ICollection<Story> Stories { get; set; } = new List<Story>();
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();



    }
}
