

namespace BRS.BLL.DTOs.Project
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public string Description { get; set; }
        public string ProjectStatusName { get; set; } = string.Empty;

    }
}
