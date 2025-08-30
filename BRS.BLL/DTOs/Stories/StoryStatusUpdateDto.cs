using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Stories
{
    public class StoryStatusUpdateDto
    {
        [Required]
        public int StoryId { get; set; }
        [Required]
        [Range(1, 4, ErrorMessage = "Status must be between 1 and 3")]
        public int StatusId { get; set; }
    }
}
