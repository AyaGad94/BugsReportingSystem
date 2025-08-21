
namespace BRS.BLL.DTOs.Bugs
{
    
    public class BugCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int ProjectId { get; set; }
        public int StoryId { get; set; }
        public int PriorityId { get; set; }
        public int SeverityId { get; set; }
        public string Status { get; set; }
        public int ReportedBy { get; set; }
        public int AssignedTo { get; set; }
        public string? ExpectedResult { get; set; }
        public string? ActualResult { get; set; }

    }
}
