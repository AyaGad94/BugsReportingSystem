using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BRS.BLL.DTOs.Project
{
    public class ProjectCreateDto
    {
        [Required(ErrorMessage = "Project name is required")]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public string ProjectStatusName { get; set; } = string.Empty;
    }
}