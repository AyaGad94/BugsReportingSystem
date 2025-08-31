namespace BRS.BLL.DTOs.Stories
{
    public class CreateStoryDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProjectId { get; set; }
        public int StatusId { get; set; } = 1; // Default to "New" status
    }
}
