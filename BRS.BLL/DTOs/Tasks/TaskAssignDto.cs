using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskAssignDto
    {
        [Required]
        public int TaskId { get; set; }
        [Required]
        public int UserId { get; set; }
    }
}
