using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BRS.BLL.DTOs.Bugs
{
    
    public class BugCreateDto
    {
        [Required, StringLength(150)]
        public string Title { get; set; } //= default!;
        [Required, StringLength(4000)]
        public string Description { get; set; } //= default!;
        public int ProjectId { get; set; }
        [Required]
        public int StoryId { get; set; }
        //[Required]
        public int PriorityId { get; set; }
        //[Required]
        public int SeverityId { get; set; }

        //[Required] public int StatusId { get; set; }
    
        public string Status { get; set; }
        //[Required]
        public int ReportedBy { get; set; }
        public int? AssignedTo { get; set; }
        //[Required, StringLength(2000)]
        public string? ExpectedResult { get; set; } // = default!;
        //[Required, StringLength(2000)]
        public string? ActualResult { get; set; } // = default!;
        // files come from form-data
        public List<IFormFile>? Files { get; set; }

    }
}