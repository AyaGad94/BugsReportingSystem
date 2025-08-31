using BRS.BLL.DTOs.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface ITaskHistoryService
    {
        Task<IEnumerable<TaskHistoryDto>> GetTaskHistoryAsync(int taskId);
        //Task<TaskHistoryDto> CreateTaskHistoryAsync(TaskHistoryCreateDto dto);
        Task LogTaskAssignmentAsync(int taskId, int? oldUserId, int? newUserId, int actionByUserId);
        Task LogTaskStatusChangeAsync(int taskId, int oldStatusId, int newStatusId, int actionByUserId);
        Task LogTaskPriorityChangeAsync(int taskId, int oldPriorityId, int newPriorityId, int actionByUserId);
        Task LogTaskTitleChangeAsync(int taskId, string oldTitle, string newTitle, int actionByUserId);
        Task LogTaskDescriptionChangeAsync(int taskId, string oldDescription, string newDescription, int actionByUserId);
    }
}
