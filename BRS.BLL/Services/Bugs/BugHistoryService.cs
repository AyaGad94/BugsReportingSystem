using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugHistoryService : IBugHistoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BugHistoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BugHistoryDto>> GetAllAsync()
        {
            var entities = await _unitOfWork.BugHistories.GetAllWithUserAsync();
            return _mapper.Map<IEnumerable<BugHistoryDto>>(entities);
        }


        public async Task<BugHistoryDto?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.BugHistories.GetByIdWithUserAsync(id);
            return _mapper.Map<BugHistoryDto>(entity);
        }
        public async Task<IEnumerable<BugHistoryDto>> GetByBugIdAsync(int bugId)
        {
            var entities = await _unitOfWork.BugHistories
                .GetByBugIdAsync(bugId); // repository handles Include(h => h.ChangedByUser)

            return _mapper.Map<IEnumerable<BugHistoryDto>>(entities);
        }

        public async Task<BugHistoryDto> CreateAsync(BugHistoryDto dto)
        {
            var entity = _mapper.Map<BugHistory>(dto);

            // Do NOT set entity.Id; EF will generate it
            await _unitOfWork.BugHistories.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Reload the entity including ChangedByUser
            var entityWithUser = await _unitOfWork.BugHistories.GetByIdWithUserAsync(entity.Id);

            return _mapper.Map<BugHistoryDto>(entityWithUser);
        }

        public async Task<BugHistoryDto?> UpdateAsync(int id, BugHistoryDto dto)
        {
            var entity = await _unitOfWork.BugHistories.GetByIdAsync(id);
            if (entity == null) return null;

            entity.BugId = dto.BugId;
            entity.ChangedBy = dto.ChangedBy;
            entity.OldStatus = dto.OldStatus;
            entity.NewStatus = dto.NewStatus;
            entity.ChangedField = dto.ChangedField;
            entity.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.BugHistories.UpdateAsync(entity);
            await _unitOfWork.CompleteAsync();

            // reload including User
            var updated = await _unitOfWork.BugHistories.GetByIdWithUserAsync(id);
            return _mapper.Map<BugHistoryDto>(updated);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.BugHistories.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.BugHistories.DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
