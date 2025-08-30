using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllAsync();
        Task<TaskDto> GetByIdAsync(int id);
        Task<TaskDto> CreateAsync(TaskCreateDto dto);
        Task<bool> UpdateAsync(int id, TaskUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<TaskDto>> GetTasksByStoryIdAsync(int storyId);
        Task<TaskDto> AssignTaskAsync(TaskAssignDto dto);
        Task<TaskDto> UnassignTaskAsync(int taskId);
        Task<bool> UpdateTaskStatusAsync(TaskStatusUpdateDto dto);
    }
}
