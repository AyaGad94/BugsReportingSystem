using BRS.DAL.Models;
using System.Collections.Generic;

namespace BRS.DAL.Models
{
    public class ProjectStatus : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
