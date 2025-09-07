using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BRS.BLL.DTOs.Bugs
{
    
    public class BugCreateDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int StoryId { get; set; }
        [Required]
        public int PriorityId { get; set; }
        [Required]
        public int SeverityId { get; set; }
        [Required]
        public int StatusId { get; set; }
        [Required]
        public int AssignedTo { get; set; }
        [Required]
        public string ExpectedResult { get; set; }
        [Required]
        public string ActualResult { get; set; }
        [Required]
        public bool IsDeleted { get; set; }
      
        //public string Status { get; set; }
        //public int ReportedBy { get; set; }
        //public List<IFormFile>? Files { get; set; }
    }
}