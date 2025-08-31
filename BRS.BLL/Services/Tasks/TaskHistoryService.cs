using AutoMapper;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BRS.BLL.Services.Tasks
{
    public class TaskHistoryService : ITaskHistoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TaskHistoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TaskHistoryDto>> GetTaskHistoryAsync(int taskId)
        {
            var taskHistory = await _unitOfWork.TaskHistories.GetTaskHistoryWithDetailsAsync(taskId);
            return _mapper.Map<IEnumerable<TaskHistoryDto>>(taskHistory);
        }
        //Task<TaskHistoryDto> CreateTaskHistoryAsync(TaskHistoryCreateDto dto);
        public async Task LogTaskAssignmentAsync(int taskId, int? oldUserId, int? newUserId, int actionByUserId)
        {
            string action;
            if (oldUserId == null && newUserId != null)
                action = "ASSIGN";
            else if (oldUserId != null && newUserId == null)
                action = "UNASSIGN";
            else if (oldUserId != newUserId)
                action = "REASSIGN";
            else
                return; // No change

            var taskHistory = new TaskHistory
            {
                TaskId = taskId,
                Action = action,
                FieldName = "AssignedUser",
                OldUserId = oldUserId,
                NewUserId = newUserId,
                ActionByUserId = actionByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TaskHistories.AddAsync(taskHistory);
            await _unitOfWork.CompleteAsync();
        }
        public async Task LogTaskStatusChangeAsync(int taskId, int oldStatusId, int newStatusId, int actionByUserId)
        {
            if (oldStatusId == newStatusId) return; // No change

            var oldStatus = await _unitOfWork.Tasks.GetTaskStatusNameAsync(oldStatusId);
            var newStatus = await _unitOfWork.Tasks.GetTaskStatusNameAsync(newStatusId);

            var taskHistory = new TaskHistory
            {
                TaskId = taskId,
                Action = "STATUS_CHANGE",
                FieldName = "Status",
                OldValue = oldStatus,
                NewValue = newStatus,
                ActionByUserId = actionByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TaskHistories.AddAsync(taskHistory);
            await _unitOfWork.CompleteAsync();
        }
        public async Task LogTaskPriorityChangeAsync(int taskId, int oldPriorityId, int newPriorityId, int actionByUserId)
        {
            if (oldPriorityId == newPriorityId) return; // No change

            var oldPriority = await _unitOfWork.Tasks.GetPriorityNameAsync(oldPriorityId);
            var newPriority = await _unitOfWork.Tasks.GetPriorityNameAsync(newPriorityId);

            var taskHistory = new TaskHistory
            {
                TaskId = taskId,
                Action = "PRIORITY_CHANGE",
                FieldName = "Priority",
                OldValue = oldPriority,
                NewValue = newPriority,
                ActionByUserId = actionByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TaskHistories.AddAsync(taskHistory);
            await _unitOfWork.CompleteAsync();
        }
        public async Task LogTaskTitleChangeAsync(int taskId, string oldTitle, string newTitle, int actionByUserId)
        {
            if (oldTitle == newTitle) return; // No change

            var taskHistory = new TaskHistory
            {
                TaskId = taskId,
                Action = "TITLE_CHANGE",
                FieldName = "Title",
                OldValue = oldTitle,
                NewValue = newTitle,
                ActionByUserId = actionByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TaskHistories.AddAsync(taskHistory);
            await _unitOfWork.CompleteAsync();
        }
        public async Task LogTaskDescriptionChangeAsync(int taskId, string oldDescription, string newDescription, int actionByUserId)
        {
            if (oldDescription == newDescription) return; // No change

            var taskHistory = new TaskHistory
            {
                TaskId = taskId,
                Action = "DESCRIPTION_CHANGE",
                FieldName = "Description",
                OldValue = oldDescription,
                NewValue = newDescription,
                ActionByUserId = actionByUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.TaskHistories.AddAsync(taskHistory);
            await _unitOfWork.CompleteAsync();
        }
    }
}

