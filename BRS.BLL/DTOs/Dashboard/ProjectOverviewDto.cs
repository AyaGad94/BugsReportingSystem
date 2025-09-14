using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class ProjectOverviewDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public decimal BugsPercentage { get; set; }
        public int OpenBugs { get; set; }
        public int ClosedBugs { get; set; }
    }
}
