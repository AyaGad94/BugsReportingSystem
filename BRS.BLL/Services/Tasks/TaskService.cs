using AutoMapper;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Models;

namespace BRS.BLL.Services.Tasks
{
    public class TaskService : ITaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITaskHistoryService _taskHistoryService;
        private readonly WebSocketConnectionManager _wsManager;
        private readonly INotificationService _notificationService;

        public TaskService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ITaskHistoryService taskHistoryService,
            WebSocketConnectionManager wsManager,
            INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _taskHistoryService = taskHistoryService;
            _wsManager = wsManager;
            _notificationService = notificationService;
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

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(id);
            return task != null ? _mapper.Map<TaskDto>(task) : null;
        }

        public async Task<TaskDto> CreateAsync(TaskCreateDto dto)
        {
            var story = await _unitOfWork.Stories.GetByIdWithDetailsAsync(dto.StoryId);
            if (story == null)
                throw new ArgumentException($"Story with ID {dto.StoryId} not found.");

            if (dto.UserId.HasValue)
                await ValidateUserForTaskAssignment(dto.UserId.Value, dto.StoryId);

            var taskEntity = _mapper.Map<DAL.Models.TaskEntity>(dto);
            await _unitOfWork.Tasks.AddAsync(taskEntity);
            await _unitOfWork.CompleteAsync();

            var assignedUser = await _unitOfWork.Users.GetByIdAsync(taskEntity.UserId);
            if (assignedUser != null)
            {
                var message = $" {assignedUser.Username} was assigned to Task #{taskEntity.Id}: {taskEntity.Title}";
                await _wsManager.SendMessageAsync(message);
                await _notificationService.AddAsync(
                    assignedUser.Id,
                    message,
                    "TaskAssigned",
                    new { taskId = taskEntity.Id, title = taskEntity.Title }
                );
            }

            return _mapper.Map<TaskDto>(taskEntity);
        }

        public async Task<bool> UpdateAsync(int id, TaskUpdateDto dto, int actionByUserId)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(id);
            if (existingTask == null) return false;

            if (dto.UserId.HasValue && dto.UserId != existingTask.UserId)
                await ValidateUserForTaskAssignment(dto.UserId.Value, dto.StoryId);

            var oldUserId = existingTask.UserId;
            var oldPriorityId = existingTask.PriorityId;
            var oldStatusId = existingTask.StatusId;
            var oldTitle = existingTask.Title;
            var oldDescription = existingTask.Description;

            _mapper.Map(dto, existingTask);
            _unitOfWork.Tasks.UpdateAsync(existingTask);
            await _unitOfWork.CompleteAsync();

            if (oldUserId != existingTask.UserId)
                await _taskHistoryService.LogTaskAssignmentAsync(id, oldUserId, existingTask.UserId, actionByUserId);

            if (oldPriorityId != existingTask.PriorityId)
                await _taskHistoryService.LogTaskPriorityChangeAsync(id, oldPriorityId, existingTask.PriorityId, actionByUserId);

            if (oldStatusId != existingTask.StatusId)
                await _taskHistoryService.LogTaskStatusChangeAsync(id, oldStatusId, existingTask.StatusId, actionByUserId);

            if (oldTitle != existingTask.Title)
                await _taskHistoryService.LogTaskTitleChangeAsync(id, oldTitle, existingTask.Title, actionByUserId);

            if (oldDescription != existingTask.Description)
                await _taskHistoryService.LogTaskDescriptionChangeAsync(id, oldDescription, existingTask.Description, actionByUserId);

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

        public async Task<TaskDto> AssignTaskAsync(TaskAssignDto dto, int actionByUserId)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(dto.TaskId);
            if (task == null)
                throw new ArgumentException($"Task Assigning failed, Task with ID {dto.TaskId} not found");

            await ValidateUserForTaskAssignment(dto.UserId, task.StoryId);

            var oldUserId = task.UserId;
            task.UserId = dto.UserId;

            _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.CompleteAsync();

            var assignedUser = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            var taskDetails = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId);

            if (assignedUser != null && taskDetails != null)
            {
                var message = $" {assignedUser.Username} was assigned to Task #{taskDetails.Id}: {taskDetails.Title}";
                await _wsManager.SendMessageAsync(message);
            }


            await _taskHistoryService.LogTaskAssignmentAsync(dto.TaskId, oldUserId, dto.UserId, actionByUserId);

            var assignedUser = await _unitOfWork.Users.GetByIdAsync(dto.UserId);
            if (assignedUser != null)
            {
                var message = $" {assignedUser.Username} was assigned to Task #{task.Id}: {task.Title}";
                await _wsManager.SendMessageAsync(message);
                await _notificationService.AddAsync(
                    assignedUser.Id,
                    message,
                    "TaskAssigned",
                    new { taskId = task.Id, title = task.Title }
                );
            }

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<TaskDto> UnassignTaskAsync(int taskId, int actionByUserId)
        {
            var task = await _unitOfWork.Tasks.GetByIdWithDetailsAsync(taskId);
            if (task == null)
                throw new ArgumentException($"Task with ID {taskId} not found");

            var oldUserId = task.UserId;
            task.UserId = null;

            _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.CompleteAsync();

            await _taskHistoryService.LogTaskAssignmentAsync(taskId, oldUserId, null, actionByUserId);

            if (oldUserId.HasValue)
            {
                var oldUser = await _unitOfWork.Users.GetByIdAsync(oldUserId.Value);
                if (oldUser != null)
                {
                    var message = $" You were unassigned from Task #{task.Id}: {task.Title}";
                    await _notificationService.AddAsync(
                        oldUser.Id,
                        message,
                        "TaskUnassigned",
                        new { taskId = task.Id, title = task.Title }
                    );
                }
            }

            return _mapper.Map<TaskDto>(task);
        }

        public async Task<bool> UpdateTaskStatusAsync(TaskStatusUpdateDto dto, int actionByUserId)
        {
            var existingTask = await _unitOfWork.Tasks.GetByIdAsync(dto.TaskId);
            if (existingTask == null) return false;

            var oldStatusId = existingTask.StatusId;
            existingTask.StatusId = dto.StatusId;

            _unitOfWork.Tasks.UpdateAsync(existingTask);
            await _unitOfWork.CompleteAsync();

            await _taskHistoryService.LogTaskStatusChangeAsync(dto.TaskId, oldStatusId, dto.StatusId, actionByUserId);
            return true;
        }

        private async Task ValidateUserForTaskAssignment(int userId, int storyId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            if (user.RoleId != 2)
                throw new ArgumentException("Only developers can be assigned to tasks");

            var story = await _unitOfWork.Stories.GetByIdWithDetailsAsync(storyId);
            var projectMembers = await _unitOfWork.ProjectMembers.GetAllAsync();
            var isProjectMember = projectMembers.Any(pm => pm.ProjectId == story.ProjectId && pm.UserId == userId);

            if (!isProjectMember)
                throw new ArgumentException("User must be a member of the project to be assigned to tasks");
        }
    }
}
