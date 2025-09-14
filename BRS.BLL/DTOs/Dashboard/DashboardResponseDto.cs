using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class DashboardResponseDto
    {
        public DashboardSummaryDto Summary { get; set; } = new();
        public List<ProjectOverviewDto> ProjectOverviews { get; set; } = new();
        public List<ProjectProgressDto> ProjectProgress { get; set; } = new();
        public List<RecentActivityDto> RecentActivities { get; set; } = new();
        public List<MyProjectDto> MyProjects { get; set; } = new();
    }
}
