using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class MyProjectDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectStatus { get; set; } = string.Empty;
        public decimal CompletionPercentage { get; set; }
        public int CompletedWork { get; set; }
        public int TotalWork { get; set; }
    }
}
