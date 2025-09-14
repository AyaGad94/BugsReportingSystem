using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectMember;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BRS.BLL.Services.WebSockets;
using BRS.BLL.Services.Notifications;

namespace BRS.BLL.Services.Projects
{
    public class ProjectMemberService : IProjectMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly WebSocketConnectionManager _wsManager;

        public ProjectMemberService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
            _notificationService = notificationService;
        }
       
        public async Task<ProjectMemberDto> AssignUserAsync(ProjectMemberDto dto)
        {
            var projectMember = _mapper.Map<ProjectMember>(dto);

            await _unitOfWork.ProjectMembers.AddAsync(projectMember);
            await _unitOfWork.CompleteAsync();

            // reload with Project & User
            var result = await _unitOfWork.ProjectMembers.GetWithDetailsAsync(projectMember.Id);

            if (result?.User != null && result?.Project != null)
            {
                var message = $" You were assigned to Project '{result.Project.Name}'";

                await _notificationService.AddAsync(
                    result.User.Id,
                    message,
                    "ProjectAssigned",
                    new { projectId = result.Project.Id, projectName = result.Project.Name }
                );

                await _wsManager.SendMessageAsync(message);
            }


            return _mapper.Map<ProjectMemberDto>(result);
        }

        public async Task<List<ProjectMemberDto>> GetAllMembersAsync()
        {
            var members = await _unitOfWork.ProjectMembers.GetAllAsync();
            var result = new List<ProjectMemberDto>();

            foreach (var pm in members)
            {
                var project = await _unitOfWork.Projects.GetByIdAsync(pm.ProjectId);
                var user = await _unitOfWork.Users.GetByIdAsync(pm.UserId);
                var role = await _unitOfWork.Roles.GetByIdAsync(user.RoleId);

                result.Add(new ProjectMemberDto
                {
                    Id = pm.Id,
                    ProjectId = pm.ProjectId,
                    UserId = pm.UserId,
                    ProjectName = project?.Name,
                    UserName = user?.Username,
                    RoleId = user.RoleId,          //  Fix: include RoleId
                    RoleName = role?.Type          //  Fix: include RoleName
                });
            }

            return result;
        }
        
        public async Task<ProjectMemberUserDto> AssignByNamesAsync(ProjectMemberAssignDto dto)
        {
            var project = (await _unitOfWork.Projects.GetAllAsync())
                .FirstOrDefault(p => p.Name.Equals(dto.ProjectName, StringComparison.OrdinalIgnoreCase));
            if (project == null)
                throw new Exception($"Project '{dto.ProjectName}' not found.");

            var user = (await _unitOfWork.Users.GetAllAsync())
                .FirstOrDefault(u => u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase));
            if (user == null)
                throw new Exception($"User '{dto.Username}' not found.");

            var exists = (await _unitOfWork.ProjectMembers.GetAllAsync())
                .Any(pm => pm.ProjectId == project.Id && pm.UserId == user.Id);
            if (exists)
                throw new Exception("User is already assigned to this project.");

            var projectMember = new ProjectMember
            {
                ProjectId = project.Id,
                UserId = user.Id
            };

            await _unitOfWork.ProjectMembers.AddAsync(projectMember);
            await _unitOfWork.CompleteAsync();

            await _wsManager.SendMessageAsync($" {user.Username} was assigned to project '{project.Name}'.");

            await _notificationService.AddAsync( user.Id, $" You were assigned to Project '{project.Name}'", "ProjectAssigned",
            new { projectId = project.Id, projectName = project.Name });



            var role = await _unitOfWork.Roles.GetByIdAsync(user.RoleId);

            return new ProjectMemberUserDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                RoleId = user.RoleId,            //  Fix: include RoleId
                RoleName = role?.Type
            };
        }

        public async Task RemoveAsync(int projectId, int userId)
        {
            var member = (await _unitOfWork.ProjectMembers.GetAllAsync())
                .FirstOrDefault(pm => pm.ProjectId == projectId && pm.UserId == userId);
            if (member != null)
            {
                _unitOfWork.ProjectMembers.DeleteAsync(member);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<List<ProjectMemberDto>> GetMembersAsync(int projectId)
        {
            var members = (await _unitOfWork.ProjectMembers.GetAllAsync())
                .Where(pm => pm.ProjectId == projectId)
                .ToList();

            var result = new List<ProjectMemberDto>();
            foreach (var pm in members)
            {
                var project = await _unitOfWork.Projects.GetByIdAsync(pm.ProjectId);
                var user = await _unitOfWork.Users.GetByIdAsync(pm.UserId);
                var role = await _unitOfWork.Roles.GetByIdAsync(user.RoleId);

                result.Add(new ProjectMemberDto
                {
                    Id = pm.Id,
                    ProjectId = pm.ProjectId,
                    UserId = pm.UserId,
                    ProjectName = project?.Name,
                    UserName = user?.Username,
                    RoleId = user.RoleId,        //  Fix
                    RoleName = role?.Type
                });
            }

            return result;
        }

        public async Task<IEnumerable<ProjectMemberUserDto>> GetUsersByProjectIdAsync(int projectId)
        {
            var members = (await _unitOfWork.ProjectMembers.GetAllAsync())
                .Where(pm => pm.ProjectId == projectId)
                .ToList();

            var result = new List<ProjectMemberUserDto>();

            foreach (var pm in members)
            {
                var user = await _unitOfWork.Users.GetByIdAsync(pm.UserId);
                var role = await _unitOfWork.Roles.GetByIdAsync(user.RoleId);

                result.Add(new ProjectMemberUserDto
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    RoleId = user.RoleId,        //  Fix
                    RoleName = role?.Type
                });
            }

            return result;
        }
    }
}
