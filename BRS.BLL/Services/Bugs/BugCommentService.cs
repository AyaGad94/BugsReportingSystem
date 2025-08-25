using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugCommentService : IBugCommentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BugCommentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BugCommentDto>> GetCommentsByBugIdAsync(int bugId)
        {
            var comments = await _unitOfWork.BugComments.GetCommentsByBugIdAsync(bugId);
            return _mapper.Map<IEnumerable<BugCommentDto>>(comments);
        }

        public async Task<BugCommentDto?> GetByIdAsync(int id)
        {
            var comment = await _unitOfWork.BugComments.GetByIdAsync(id);
            return comment == null ? null : _mapper.Map<BugCommentDto>(comment);
        }

        public async Task<BugCommentDto> CreateAsync(CreateBugCommentDto dto)
        {
            var entity = _mapper.Map<BugComment>(dto);
            var added = await _unitOfWork.BugComments.AddAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<BugCommentDto>(added);
        }

        public async Task<bool> UpdateAsync(int id, CreateBugCommentDto dto)
        {
            var existing = await _unitOfWork.BugComments.GetByIdAsync(id);
            if (existing == null) return false;

            // Map updated fields
            existing.Content = dto.Content;
            existing.UserId = dto.UserId;
            existing.BugId = dto.BugId;

            var updated = await _unitOfWork.BugComments.UpdateAsync(existing);
            if (updated) await _unitOfWork.CompleteAsync();

            return updated;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deleted = await _unitOfWork.BugComments.DeleteAsync(id);
            if (deleted) await _unitOfWork.CompleteAsync();
            return deleted;
        }
    }
}
