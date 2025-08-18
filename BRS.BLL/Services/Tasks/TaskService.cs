using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using BRS.DAL.Interfaces;
using BRS.BLL.DTOs.Tasks;
using BRS.BLL.Interfaces;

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
            var taskEntity = _mapper.Map<DAL.Models.TaskEntity>(dto);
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
    }
}
