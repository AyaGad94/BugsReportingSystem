namespace BRS.BLL.DTOs.Stories
{
    public class StoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; }
        public int ProjectId { get; set; }
        public int StatusId { get; set; }
    }
}
