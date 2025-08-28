using AutoMapper;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Tasks
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IProjectMemberService _projectMemberService;

        public TaskService(IUnitOfWork unitOfWork, IMapper mapper, IProjectMemberService projectMemberService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _projectMemberService = projectMemberService;
        }

        public async Task<IEnumerable<TaskDto>> GetAllAsync()
        {
            var tasks = await _unitOfWork.Tasks.GetAllWithDetailsAsync();
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }
        public async Task<IEnumerable<TaskDto>> GetTasksByStoryIdAsync(int storyId)
        {
            var tasks = await _unitOfWork.Tasks.GetTasksByStoryIdAsync(storyId);
            return _mapper.Map<IEnumerable<TaskDto>>(tasks);
        }
        public async Task<TaskDto> GetByIdAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(id);
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> CreateAsync(TaskCreateDto dto)
        {
            var taskEntity = _mapper.Map<DAL.Models.TaskEntity>(dto);
            // need here to check if the StoryId is valid #AA
            await _unitOfWork.Tasks.AddAsync(taskEntity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<TaskDto>(taskEntity);
        }

        public async Task<bool> UpdateAsync(int id, TaskUpdateDto dto)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (existingTask == null) return false;

            _mapper.Map(dto, existingTask);
            _unitOfWork.Tasks.UpdateAsync(existingTask);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (existingTask == null) return false;

            _unitOfWork.Tasks.DeleteAsync(existingTask);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<TaskDto> AssignTaskAsync(TaskAssignDto dto)
        {
            // Steps I need to do, in order to ensure the validation
            // 1. Check if the task exists
            // 2. Check if the user exists
            // 3. Check if the user is a member of the project
            // 4. Check if the user is a developer
            // 5. Assign the task to the user
            // 6. Save changes

            var task = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId);
            if (task == null)
            {
                throw new ArgumentException($"Task Assigning failed, Task with ID {dto.TaskId} not found");
            }
            var user = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            if (user == null)
            {
                throw new ArgumentException($"Task Assigning failed, User with ID {dto.UserId} not found");
            }
            if (user.RoleId != 2)
            {
                throw new ArgumentException("Only developers can be assigned to tasks");
            }
            var isMember = await _unitOfWork.ProjectMembers.ExistsAsync(task.Story.ProjectId, dto.UserId);
            if (!isMember)
            {
                throw new ArgumentException("User must be a member of the project to be assigned to tasks.");
            }
            task.UserId = dto.UserId;
            _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.CompleteAsync();
            // will Enhance It
            //var projectId = task.Story.ProjectId;
            //var projectMembers = await _projectMemberService.GetMembersAsync(projectId);
            //for (int i = 0; i < projectMembers.Count; i++)
            //{
            //    DTOs.ProjectMember.ProjectMemberDto? members = projectMembers[i];
            //    if (members.UserId == dto.UserId)
            //    {
            //        if (user.RoleId == 2)
            //        {
            //        }
            //    }
            //}
            return _mapper.Map<TaskDto>(task); 
        }
    }
}
