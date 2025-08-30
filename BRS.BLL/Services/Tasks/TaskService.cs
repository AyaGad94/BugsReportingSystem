using AutoMapper;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;

namespace BRS.BLL.Services.Tasks
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public TaskService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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
            var story = await _unitOfWork.Stories.GetByIdWithDetailsAsync(dto.StoryId);
            if (story == null)
            {
                throw new ArgumentException($"Story with ID {dto.StoryId} not found.");
            }

            if (dto.UserId.HasValue)
            {
                await ValidateUserForTaskAssignment(dto.UserId.Value, dto.StoryId);
            }

            var taskEntity = _mapper.Map<DAL.Models.TaskEntity>(dto);
            await _unitOfWork.Tasks.AddAsync(taskEntity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<TaskDto>(taskEntity);
        }
        public async Task<bool> UpdateAsync(int id, TaskUpdateDto dto)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (existingTask == null) return false;

            if (dto.UserId.HasValue && dto.UserId != existingTask.UserId)
            {
                await ValidateUserForTaskAssignment(dto.UserId.Value, dto.StoryId);
            }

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
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(dto.TaskId);
            if (task == null)
            {
                throw new ArgumentException($"Task Assigning failed, Task with ID {dto.TaskId} not found");
            }

            await ValidateUserForTaskAssignment(dto.UserId, task.StoryId);

            task.UserId = dto.UserId;
            _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<TaskDto>(task); 
        }
        public async Task<TaskDto> UnassignTaskAsync(int taskId)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(taskId);
            if (task == null)
            {
                throw new ArgumentException($"Task with ID {taskId} not found");
            }
            task.UserId = null;
            _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<TaskDto>(task);
        }
        public async Task<bool> UpdateTaskStatusAsync(TaskStatusUpdateDto dto)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId);
            if (existingTask == null)
            {
                return false;
            }
            existingTask.StatusId = dto.StatusId;
            _unitOfWork.Tasks.UpdateAsync(existingTask);
            await _unitOfWork.CompleteAsync();
            return true;
        }
        private async Task ValidateUserForTaskAssignment(int userId, int storyId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
            {
                throw new ArgumentException($"User with ID {userId} not found");
            }

            if (user.RoleId != 2)
            {
                throw new ArgumentException("Only developers can be assigned to tasks");
            }

            var story = await _unitOfWork.Stories.GetByIdWithDetailsAsync(storyId);
            var projectMembers = await _unitOfWork.ProjectMembers.GetAllAsync();
            var isProjectMember = projectMembers.Any(pm => pm.ProjectId == story.ProjectId && pm.UserId == userId);

            if (!isProjectMember)
            {
                throw new ArgumentException("User must be a member of the project to be assigned to tasks");
            }
        }
    }
}