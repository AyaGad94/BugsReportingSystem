using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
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
            var entities = await _unitOfWork.BugHistories.GetAllAsync();
            return _mapper.Map<IEnumerable<BugHistoryDto>>(entities);
        }

        public async Task<BugHistoryDto?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.BugHistories.GetByIdAsync(id);
            return _mapper.Map<BugHistoryDto>(entity);
        }

        public async Task<IEnumerable<BugHistoryDto>> GetByBugIdAsync(int bugId)
        {
            var entities = await _unitOfWork.BugHistories.GetByBugIdAsync(bugId);
            return _mapper.Map<IEnumerable<BugHistoryDto>>(entities);
        }

        public async Task<BugHistoryDto> CreateAsync(BugHistoryDto dto)
        {
            var entity = _mapper.Map<BugHistory>(dto);
            await _unitOfWork.BugHistories.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<BugHistoryDto>(entity);
        }

        public async Task<BugHistoryDto?> UpdateAsync(int id, BugHistoryDto dto)
        {
            var entity = await _unitOfWork.BugHistories.GetByIdAsync(id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);
            _unitOfWork.BugHistories.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<BugHistoryDto>(entity);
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
