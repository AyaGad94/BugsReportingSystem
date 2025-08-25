using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugCommentService : IBugCommentService
    {
        private readonly IBugCommentRepository _bugCommentRepository;
        private readonly IMapper _mapper;

        public BugCommentService(IBugCommentRepository bugCommentRepository, IMapper mapper)
        {
            _bugCommentRepository = bugCommentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BugCommentDto>> GetCommentsByBugIdAsync(int bugId)
        {
            var comments = await _bugCommentRepository.GetCommentsByBugIdAsync(bugId);
            return _mapper.Map<IEnumerable<BugCommentDto>>(comments);
        }

        public async Task<BugCommentDto?> GetByIdAsync(int id)
        {
            var comment = await _bugCommentRepository.GetByIdAsync(id);
            return comment == null ? null : _mapper.Map<BugCommentDto>(comment);
        }

        public async Task<BugCommentDto> CreateAsync(CreateBugCommentDto dto)
        {
            var entity = _mapper.Map<BugComment>(dto);
            var added = await _bugCommentRepository.AddAsync(entity);
            await _bugCommentRepository.SaveChangesAsync();
            return _mapper.Map<BugCommentDto>(added);
        }

        public async Task<bool> UpdateAsync(int id, CreateBugCommentDto dto)
        {
            var existing = await _bugCommentRepository.GetByIdAsync(id);
            if (existing == null) return false;

            // Map updated fields
            existing.Content = dto.Content;
            existing.UserId = dto.UserId;
            existing.BugId = dto.BugId;

            var updated = await _bugCommentRepository.UpdateAsync(existing);
            if (updated) await _bugCommentRepository.SaveChangesAsync();

            return updated;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deleted = await _bugCommentRepository.DeleteAsync(id);
            if (deleted) await _bugCommentRepository.SaveChangesAsync();
            return deleted;
        }
    }
}
