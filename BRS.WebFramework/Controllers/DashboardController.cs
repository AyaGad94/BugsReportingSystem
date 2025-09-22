using BRS.BLL.DTOs.Dashboard;
using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace BRS.WebFramework.Controllers
{
    /// <summary>
    /// Unified Dashboard API for Admin, Developer, and Tester roles
    /// Provides role-based data filtering and comprehensive dashboard metrics
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : BaseController
    {
        private readonly IDashboardService _dashboardService;
        private readonly IUserService _userService;

        public DashboardController(
            IDashboardService dashboardService,
            IUserService userService,
            IStringLocalizer<SharedResource> localizer)
            : base(localizer)
        {
            _dashboardService = dashboardService;
            _userService = userService;
        }

        /// <summary>
        /// Get complete dashboard data for the authenticated user
        /// Returns all dashboard sections: summary, project overviews, progress, activities, and my projects
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard([FromQuery] bool retrieve_all)
        {
            try
            {
                var (userId, userRole) = await GetUserInfo();
                bool actualRetrieveAll = userRole == 1 && retrieve_all;
                var request = new DashboardRequestDto
                {
                    RetrieveAllProjects = actualRetrieveAll
                };

                var dashboardData = await _dashboardService.GetDashboardDataAsync(userId, userRole, request);

                return LocalizedResponse(dashboardData, "DashboardDataRetrievedSuccess", "DashboardDataRetrievalFailed");
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
        }

        /// <summary>
        /// Get top summary metrics
        /// - Admin: all projects, all overdue tasks/bugs
        /// - Developer/Tester: assigned projects, own overdue tasks/bugs
        /// </summary>
  
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummaryMetrics([FromQuery] bool retrieve_all = false)
        {
            var (userId, userRole) = await GetUserInfo();
            bool actualRetrieveAll = userRole == 1 && retrieve_all;
            var summary = await _dashboardService.GetSummaryMetricsAsync(userId, userRole, actualRetrieveAll);

            return LocalizedResponse(summary, "SummaryMetricsRetrievedSuccess", "SummaryMetricsRetrievalFailed");
        }

        /// <summary>
        /// Get per-project overview with task counts and bug percentages
        /// Role-based filtering applied automatically
        /// </summary>
        [HttpGet("project-overviews")]
        public async Task<IActionResult> GetProjectOverviews([FromQuery] bool retrieve_all = false)
        {
            try
            {
                var (userId, userRole) = await GetUserInfo();
                bool actualRetrieveAll = userRole == 1 && retrieve_all;
                var overviews = await _dashboardService.GetProjectOverviewsAsync(userId, userRole, actualRetrieveAll);

                return LocalizedSuccess("ProjectOverviewsRetrievedSuccess", overviews);
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
            catch (Exception ex)
            {
                return LocalizedFailure("ProjectOverviewsRetrievalFailed", ex.Message);
            }
        }

        /// <summary>
        /// Get project progress overview with health ratios
        /// </summary>
        /// <param name="projectId">Optional: filter by specific project</param>
        [HttpGet("project-progress")]
        public async Task<IActionResult> GetProjectProgress([FromQuery] bool retrieve_all = false, [FromQuery] int? projectId = null)
        {
            try
            {
                var (userId, userRole) = await GetUserInfo();
                bool actualRetrieveAll = userRole == 1 && retrieve_all;
                var progress = await _dashboardService.GetProjectProgressAsync(userId, userRole, actualRetrieveAll, projectId);

                return LocalizedSuccess("ProjectProgressRetrievedSuccess", progress);
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
            catch (Exception ex)
            {
                return LocalizedFailure("ProjectProgressRetrievalFailed", ex.Message);
            }
        }

        /// <summary>
        /// Get recent activity/notifications for the authenticated user
        /// </summary>
        /// <param name="limit">Number of recent activities to return (default: 10)</param>
        [HttpGet("recent-activities")]
        public async Task<IActionResult> GetRecentActivities([FromQuery] int limit = 10)
        {
            try
            {
                var (userId, _) = await GetUserInfo();
                var activities = await _dashboardService.GetRecentActivitiesAsync(userId, limit);

                return LocalizedSuccess("RecentActivitiesRetrievedSuccess", activities);
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
            catch (Exception ex)
            {
                return LocalizedFailure("RecentActivitiesRetrievalFailed", ex.Message);
            }
        }

        /// <summary>
        /// Get projects the user is a member of with completion percentages
        /// </summary>
        [HttpGet("my-projects")]
        public async Task<IActionResult> GetMyProjects()
        {
            try
            {
                var (userId, _) = await GetUserInfo();
                var myProjects = await _dashboardService.GetMyProjectsAsync(userId);

                return LocalizedSuccess("MyProjectsRetrievedSuccess", myProjects);
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
            catch (Exception ex)
            {
                return LocalizedFailure("MyProjectsRetrievalFailed", ex.Message);
            }
        }

        /// <summary>
        /// Search across projects, tasks, and bugs with role-based filtering
        /// </summary>
        /// <param name="keyword">Search keyword</param>
        /// <param name="filter">Optional filter: 'projects', 'tasks', 'bugs' (default: all)</param>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword, [FromQuery] string? filter = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    return LocalizedFailure("SearchKeywordRequired");
                }

                var (userId, userRole) = await GetUserInfo();
                var searchResults = await _dashboardService.SearchAsync(userId, userRole, keyword, filter);

                return LocalizedSuccess("SearchResultsRetrievedSuccess", searchResults);
            }
            catch (UnauthorizedAccessException)
            {
                return LocalizedFailure("Unauthorized");
            }
            catch (Exception ex)
            {
                return LocalizedFailure("SearchFailed", ex.Message);
            }
        }

        #region Helper Methods

        /// <summary>
        /// Get current user ID and role from JWT claims
        /// </summary>
        private async Task<(int userId, int roleId)> GetUserInfo()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                throw new UnauthorizedAccessException("User not authenticated");
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found");
            }

            return (userId, user.RoleId);
        }

        /// <summary>
        /// Get current user ID from JWT claims
        /// </summary>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
                return userId;

            throw new UnauthorizedAccessException("Unable to get current user ID");
        }

        #endregion
    }
}
