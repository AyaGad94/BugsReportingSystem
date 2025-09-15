using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class ProjectProgressDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal ProgressPercentage { get; set; }
        public decimal HealthRatio { get; set; }
        public int CompletedTasks { get; set; }
        public int TotalTasks { get; set; }
        public int ClosedBugs { get; set; }
        public int OpenBugs { get; set; }
    }
}
