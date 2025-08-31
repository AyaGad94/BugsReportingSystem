using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskStatusUpdateDto
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        [Range(1, 4, ErrorMessage = "Task Status must be between 1 and 4")]
        public int StatusId { get; set; }
    }
}
