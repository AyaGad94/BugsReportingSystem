using System;
using System.ComponentModel.DataAnnotations;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskUpdateDto
    {
        [Required]
        public int StoryId { get; set; }

        // [Required]
        public int ? UserId { get; set; }

        [Required]
        public int PriorityId { get; set; }

        //[Required]
        //public int ProjectStatusId { get; set; }
        [Required]
        public int StatusId { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        public DateTime DurationDate { get; set; }
    }
}
