using AutoMapper;
using BRS.BLL.DTOs.Dashboard;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DashboardService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<DashboardResponseDto> GetDashboardDataAsync(int userId, int roleId, DashboardRequestDto request)
        {
            bool shouldRetrieveAll = roleId == 1 && request.RetrieveAllProjects;
            var response = new DashboardResponseDto
            {
                Summary = await GetSummaryMetricsAsync(userId, roleId, shouldRetrieveAll),
                ProjectOverviews = await GetProjectOverviewsAsync(userId, roleId, shouldRetrieveAll),
                ProjectProgress = await GetProjectProgressAsync(userId, roleId, shouldRetrieveAll),
                RecentActivities = await GetRecentActivitiesAsync(userId),
                MyProjects = await GetMyProjectsAsync(userId)
            };

            return response;
        }
        //done
        public async Task<DashboardSummaryDto> GetSummaryMetricsAsync(int userId, int roleId, bool shouldRetrieveAll)
        {
            var summary = new DashboardSummaryDto();
            var excludedStatuses = new[] { 3, 4 };

            if (shouldRetrieveAll)
            {
                // Admin requesting all projects
                var allProjects = await _unitOfWork.Projects.GetAllAsync();
                summary.TotalProjects = allProjects.Count();

                var allTasks = await _unitOfWork.Tasks.GetAllAsync();
                summary.TasksOverdue = allTasks.Count(t => !excludedStatuses.Contains(t.StatusId));

                var allBugs = await _unitOfWork.Bugs.GetAllAsync();
                summary.BugsOverdue = allBugs.Count(b => !excludedStatuses.Contains(b.StatusId));
            }
            else
            {
                // Admin requesting assigned projects only, or non-admin user
                var userProjectIds = await GetUserProjectIds(userId);
                summary.TotalProjects = userProjectIds.Count;

                var userTasks = await _unitOfWork.Tasks.FindAsync(t => !excludedStatuses.Contains(t.StatusId));
                summary.TasksOverdue = userTasks.Count();

                var userBugs = await _unitOfWork.Bugs.FindAsync(b =>
                    (b.AssignedTo == userId || b.ReportedBy == userId) &&
                    !excludedStatuses.Contains(b.StatusId));
                summary.BugsOverdue = userBugs.Count();
            }

            return summary; 
        }
        
        //Done
        public async Task<List<ProjectOverviewDto>> GetProjectOverviewsAsync(int userId, int roleId, bool shouldRetrieveAll) 
        {
            var projects = shouldRetrieveAll
                ? await _unitOfWork.Projects.GetAllAsync()
                : await GetUserProjects(userId);

            var overviews = new List<ProjectOverviewDto>();

            foreach (var project in projects)
            {
                var tasks = await _unitOfWork.Tasks.FindAsync(t =>
                    t.Story.ProjectId == project.Id);

                var bugs = await _unitOfWork.Bugs.FindAsync(b =>
                    b.ProjectId == project.Id && !b.IsDeleted);

                var excludedStatuses = 3;
                var openBugs = bugs.Count(b => b.StatusId != excludedStatuses);
                var closedBugs = bugs.Count(b => b.StatusId == excludedStatuses);
                var totalBugs = openBugs + closedBugs;

                var bugsPercentage = totalBugs > 0 ? (decimal)openBugs / totalBugs * 100 : 0;

                overviews.Add(new ProjectOverviewDto
                {
                    ProjectId = project.Id,
                    ProjectName = project.Name,
                    TaskCount = tasks.Count(),
                    BugsPercentage = bugsPercentage,
                    OpenBugs = openBugs,
                    ClosedBugs = closedBugs
                });
            }       
            return overviews;
        }
        //Done
        public async Task<List<ProjectProgressDto>> GetProjectProgressAsync(int userId, int roleId, bool shouldRetrieveAll, int? projectId = null)
        {
            var projects = projectId.HasValue
                ? new[] { await _unitOfWork.Projects.GetByIdAsync(projectId.Value) }.Where(p => p != null)
                : shouldRetrieveAll ? await _unitOfWork.Projects.GetAllAsync() : await GetUserProjects(userId);

            var progressList = new List<ProjectProgressDto>();

            foreach (var project in projects)
            {
                var tasks = await _unitOfWork.Tasks.FindAsync(t =>
                    t.Story.ProjectId == project.Id);

                var bugs = await _unitOfWork.Bugs.FindAsync(b =>
                    b.ProjectId == project.Id && !b.IsDeleted);

                var excludedStatuses = new[] { 3, 4 };

                var completedTasks = tasks.Count(t => excludedStatuses.Contains(t.StatusId));
                var totalTasks = tasks.Count();
                var openBugs = bugs.Count(b => !excludedStatuses.Contains(b.StatusId));
                var closedBugs = bugs.Count(b => excludedStatuses.Contains(b.StatusId));

                var progressPercentage = totalTasks > 0 ? (decimal)completedTasks / totalTasks * 100 : 0;
                var healthRatio = openBugs > 0 ? (decimal)closedBugs / openBugs : closedBugs > 0 ? 100 : 0;

                progressList.Add(new ProjectProgressDto
                {
                    ProjectId = project.Id,
                    ProjectName = project.Name,
                    ProgressPercentage = progressPercentage,
                    HealthRatio = healthRatio,
                    CompletedTasks = completedTasks,
                    TotalTasks = totalTasks,
                    ClosedBugs = closedBugs,
                    OpenBugs = openBugs
                });
            }

            return progressList;
        }
        public async Task<List<RecentActivityDto>> GetRecentActivitiesAsync(int userId, int limit = 5)
        {
            
            var notifications = await _unitOfWork.Notifications.FindAsync(n => n.UserId == userId);
            var recentNotifications = notifications
                .OrderByDescending(n => n.CreatedAt)
                .Take(limit)
                .ToList();

            return _mapper.Map<List<RecentActivityDto>>(recentNotifications);
        }
        public async Task<List<MyProjectDto>> GetMyProjectsAsync(int userId)
        {
            var userProjects = await GetUserProjects(userId);
            var myProjects = new List<MyProjectDto>();

            foreach (var project in userProjects)
            {
                var projectStatus = await _unitOfWork.ProjectStatuses.GetByIdAsync(project.ProjectStatusId);

                var tasks = await _unitOfWork.Tasks.FindAsync(t =>
                    t.Story.ProjectId == project.Id);

                var bugs = await _unitOfWork.Bugs.FindAsync(b =>
                    b.ProjectId == project.Id && !b.IsDeleted);

                var excludedStatuses = new[] { 3, 4 };

                var completedTasks = tasks.Count(t => excludedStatuses.Contains(t.StatusId));
                var totalTasks = tasks.Count();
                var closedBugs = bugs.Count(b => excludedStatuses.Contains(b.StatusId));
                var totalBugs = bugs.Count();

                var totalWork = totalTasks + totalBugs;
                var completedWork = completedTasks + closedBugs;
                var completionPercentage = totalWork > 0 ? (decimal)completedWork / totalWork * 100 : 0;

                myProjects.Add(new MyProjectDto
                {
                    ProjectId = project.Id,
                    ProjectName = project.Name,
                    ProjectStatus = projectStatus?.Name ?? "Unknown",
                    CompletionPercentage = completionPercentage,
                    CompletedWork = completedWork,
                    TotalWork = totalWork
                });
            }

            return myProjects;
        }
        
        public async Task<SearchResultDto> SearchAsync(int userId, int roleId, string keyword, string? filter = null)
        {
            var result = new SearchResultDto();

            // Get accessible project IDs based on role
            var accessibleProjectIds = roleId == 1
                ? (await _unitOfWork.Projects.GetAllAsync()).Select(p => p.Id).ToList()
                : await GetUserProjectIds(userId);

            // Search projects
            var projects = await _unitOfWork.Projects.FindAsync(p =>
                (string.IsNullOrEmpty(filter) || filter == "projects") &&
                accessibleProjectIds.Contains(p.Id) &&
                (p.Name.Contains(keyword) || p.Description.Contains(keyword)));

            result.Projects = projects.Select(p => new SearchItemDto
            {
                Id = p.Id,
                Title = p.Name,
                Type = "Project",
                Description = p.Description,
                Status = GetProjectStatusName(p.ProjectStatusId).Result,
                CreatedAt = p.CreatedAt
            }).ToList();

            // Search tasks
            if (string.IsNullOrEmpty(filter) || filter == "tasks")
            {
                var tasks = roleId == 1
                    ? await _unitOfWork.Tasks.FindAsync(t =>
                        t.Title.Contains(keyword) || t.Description.Contains(keyword))
                    : await _unitOfWork.Tasks.FindAsync(t =>
                        t.UserId == userId &&
                        (t.Title.Contains(keyword) || t.Description.Contains(keyword)));

                result.Tasks = tasks.Select(t => new SearchItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Type = "Task",
                    Description = t.Description,
                    Status = GetTaskStatusName(t.StatusId).Result,
                    ProjectName = GetProjectNameByTask(t.Id).Result,
                    CreatedAt = t.CreatedAt
                }).ToList();
            }

            // Search bugs
            if (string.IsNullOrEmpty(filter) || filter == "bugs")
            {
                var bugs = roleId == 1
                    ? await _unitOfWork.Bugs.FindAsync(b =>
                        !b.IsDeleted &&
                        (b.Title.Contains(keyword) || b.Description.Contains(keyword)))
                    : await _unitOfWork.Bugs.FindAsync(b =>
                        !b.IsDeleted &&
                        (b.AssignedTo == userId || b.ReportedBy == userId) &&
                        (b.Title.Contains(keyword) || b.Description.Contains(keyword)));

                result.Bugs = bugs.Select(b => new SearchItemDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Type = "Bug",
                    Description = b.Description,
                    Status = GetBugStatusName(b.StatusId).Result,
                    ProjectName = GetProjectNameByBug(b.Id).Result,
                    CreatedAt = b.CreatedAt
                }).ToList();
            }

            return result;
        }


        private async Task<List<int>> GetUserProjectIds(int userId)
        {
            var projectMembers = await _unitOfWork.ProjectMembers.FindAsync(pm => pm.UserId == userId);
            return projectMembers.Select(pm => pm.ProjectId).ToList();
        }

        private async Task<IEnumerable<Project>> GetUserProjects(int userId)
        {
            var projectIds = await GetUserProjectIds(userId);
            var projects = await _unitOfWork.Projects.FindAsync(p => projectIds.Contains(p.Id));
            return projects;
        }
        private async Task<string> GetProjectStatusName(int statusId)
        {
            try
            {
                var status = await _unitOfWork.ProjectStatuses.GetByIdAsync(statusId);
                return status?.Name ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }
        private async Task<string> GetTaskStatusName(int statusId)
        {
            try
            {
                switch (statusId)
                {
                    case 1: return "To Do";
                    case 2: return "In Progress";
                    case 3: return "In Review";
                    case 4: return "Done";
                    default: return "Unknown";
                }
            }
            catch
            {
                return "Unknown";
            }
        }
        private async Task<string> GetBugStatusName(int statusId)
        {
            try
            {
                var status = await _unitOfWork.BugStatuses.GetByIdAsync(statusId);
                return status?.Name ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private async Task<string> GetProjectNameByTask(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetQueryable()
                .Include(t => t.Story)
                .ThenInclude(s => s.Project)
                .FirstOrDefaultAsync(t => t.Id == taskId);
            return task?.Story?.Project?.Name ?? "Unknown";
        }

        private async Task<string> GetProjectNameByBug(int bugId)
        {
            var bug = await _unitOfWork.Bugs.GetQueryable()
                .Include(b => b.Project)
                .FirstOrDefaultAsync(b => b.Id == bugId);
            return bug?.Project?.Name ?? "Unknown";
        }
    }
}

