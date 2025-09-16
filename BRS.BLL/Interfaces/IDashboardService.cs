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
        Task<DashboardResponseDto> GetDashboardDataAsync(int userId, int roleId);
        Task<DashboardSummaryDto> GetSummaryMetricsAsync(int userId, int roleId);
        Task<List<ProjectOverviewDto>> GetProjectOverviewsAsync(int userId, int roleId);
        Task<List<ProjectProgressDto>> GetProjectProgressAsync(int userId, int roleId, int? projectId = null);
        Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int userId, int limit = 10);
        Task<List<MyProjectDto>> GetMyProjectsAsync(int userId);
        Task<SearchResultDto> SearchAsync(int userId, int roleId, string keyword, string? filter = null);
    }
}
