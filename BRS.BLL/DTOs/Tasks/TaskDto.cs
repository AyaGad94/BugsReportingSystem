using System;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskDto
    {
        public int Id { get; set; }
        public int StoryId { get; set; }
        public int UserId { get; set; }
        public int PriorityId { get; set; }
        //public int ProjectStatusId { get; set; }
        public int TaskStatusId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DurationDate { get; set; }
    }
}
