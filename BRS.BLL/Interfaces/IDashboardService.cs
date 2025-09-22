using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Dashboard;
namespace BRS.BLL.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardDataAsync(int userId, int roleId, DashboardRequestDto request);
        Task<DashboardSummaryDto> GetSummaryMetricsAsync(int userId, int roleId, bool shouldRetrieveAll);
        Task<List<ProjectOverviewDto>> GetProjectOverviewsAsync(int userId, int roleId, bool shouldRetrieveAll);
        Task<List<ProjectProgressDto>> GetProjectProgressAsync(int userId, int roleId, bool shouldRetrieveAll, int? projectId = null);
        Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int userId, int limit = 5);
        Task<List<MyProjectDto>> GetMyProjectsAsync(int userId);
        Task<SearchResultDto> SearchAsync(int userId, int roleId, string keyword, string? filter = null);
    }
}
