using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalProjects { get; set; }
        public int TasksOverdue { get; set; }
        public int BugsOverdue { get; set; }
    }
}
