namespace BRS.BLL.DTOs.ProjectStatus
{
    public class ProjectStatusReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<ProjectDetailsDto>? Projects { get; set; }
    }

    public class ProjectDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
