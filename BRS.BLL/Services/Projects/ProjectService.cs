using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Models;
using BRS.DAL.Repositories.Projects;

namespace BRS.BLL.Services.Projects
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService; //  Injected email service
        private readonly INotificationService _notificationService;
        private readonly WebSocketConnectionManager _wsManager;

        // Add emailService to constructor
        public ProjectService(IUnitOfWork unitOfWork, IMapper mapper, IEmailService emailService, INotificationService notificationService, WebSocketConnectionManager wsManager)
        {
            _unitOfWork = unitOfWork;
            // _projectRepository = projectRepository;
            _mapper = mapper;
            _emailService = emailService;
            _notificationService = notificationService;
            _wsManager = wsManager;
        }

        public async Task<IEnumerable<ProjectDto>> GetAllAsync()
        {
            var projects = await _unitOfWork.Projects.GetProjectsWithStatusAsync();
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }
  
        public async Task<ProjectDto> AddAsync(CreateProjectDto createDto, int userId)
        {
            var status = await _unitOfWork.ProjectStatuses
                .FindAsync(s => s.Id == createDto.ProjectStatusId);

            var statusEntity = status.FirstOrDefault();

            if (statusEntity == null)
                throw new Exception("Invalid Project Status");

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("Invalid User ID");
            }

            var project = _mapper.Map<Project>(createDto);
            project.ProjectStatusId = statusEntity.Id;

            var now = DateTime.UtcNow;
            project.CreatedBy = userId;
            project.CreatedAt = now;
            project.UpdatedBy = userId;
            project.UpdatedAt = now;

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.CompleteAsync();

            var projectMember = new ProjectMember
            {
                ProjectId = project.Id,
                UserId = userId,
                CreatedBy = userId,
                CreatedAt = now
            };

            await _unitOfWork.ProjectMembers.AddAsync(projectMember);
            await _unitOfWork.CompleteAsync();
            await _notificationService.AddAsync(userId,$" You were added to Project #{project.Id}: {project.Name}","ProjectAssigned",
            new { projectId = project.Id, projectName = project.Name });
            await _wsManager.SendMessageAsync($" {user.Username} was added to Project #{project.Id}: {project.Name}");


            // Send email notification after saving
            await _emailService.SendEmailAsync(
                subject: "New Project Created",
                body: $"A new project titled <b>{project.Name}</b> has been created with status <b>{statusEntity.Name}</b> by <b>{user.Username}</b>."
            );

            return _mapper.Map<ProjectDto>(project);
        }
        public async Task<bool> UpdateAsync(ProjectDto projectDto, int userId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectDto.Id);
            if (project == null)
                return false;

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new Exception("Invalid User ID");
            }

            _mapper.Map(projectDto, project);

            project.UpdatedBy = userId;
            project.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<ProjectDto?> GetByIdAsync(int id)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            return _mapper.Map<ProjectDto>(project);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null)
                return false;

            _unitOfWork.Projects.DeleteAsync(project);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<IEnumerable<ProjectDto>> GetProjectsForUserAsync(int userId)
        {
            var projects = await _unitOfWork.Projects.GetProjectsForUserAsync(userId);
            return _mapper.Map<IEnumerable<ProjectDto>>(projects);
        }
    }
}
