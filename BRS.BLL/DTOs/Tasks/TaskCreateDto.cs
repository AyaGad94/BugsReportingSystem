using System;
using System.ComponentModel.DataAnnotations;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskCreateDto
    {
        [Required]
        public int StoryId { get; set; }

        // [Required]
        public int ? UserId { get; set; }

        [Required]
        public int PriorityId { get; set; }

        //[Required] #AG
        //public int ProjectStatusId { get; set; }#AG  
        public int StatusId { get; set; } = 1; // Default to "To Do" status

        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public DateTime DurationDate { get; set; }
    }
}
