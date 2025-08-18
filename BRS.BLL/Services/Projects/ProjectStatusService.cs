using AutoMapper;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.DAL.Interfaces;
using BRS.BLL.Interfaces;

namespace BRS.BLL.Services.Projects
{
    public class ProjectStatusService : IProjectStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProjectStatusService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProjectStatusDto>> GetAllAsync()
        {
            var entities = await _unitOfWork.ProjectStatuses.GetAllAsync();
            return _mapper.Map<IEnumerable<ProjectStatusDto>>(entities);
        }

        public async Task<ProjectStatusDto?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.ProjectStatuses.GetByIdAsync(id);
            return _mapper.Map<ProjectStatusDto>(entity);
        }

        public async Task<ProjectStatusDto> AddAsync(ProjectStatusDto dto)
        {
            var entity = _mapper.Map<BRS.DAL.Models.ProjectStatus>(dto);
            await _unitOfWork.ProjectStatuses.AddAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ProjectStatusDto>(entity);
        }

        public async Task<ProjectStatusDto?> UpdateAsync(ProjectStatusDto dto)
        {
            var entity = await _unitOfWork.ProjectStatuses.GetByIdAsync(dto.Id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);
            _unitOfWork.ProjectStatuses.UpdateAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<ProjectStatusDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.ProjectStatuses.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.ProjectStatuses.DeleteAsync(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
