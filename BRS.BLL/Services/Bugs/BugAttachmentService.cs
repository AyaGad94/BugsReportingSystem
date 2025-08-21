using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;

namespace BRS.BLL.Services
{
    public class BugAttachmentService : IBugAttachmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BugAttachmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BugAttachmentDto>> GetAllAsync()
        {
            var attachments = await _unitOfWork.BugAttachments.GetAllAsync();
            return _mapper.Map<IEnumerable<BugAttachmentDto>>(attachments);
        }

        public async Task<BugAttachmentDto> GetByIdAsync(int id)
        {
            var attachment = await _unitOfWork.BugAttachments.GetByIdAsync(id);
            return _mapper.Map<BugAttachmentDto>(attachment);
        }

        public async Task<IEnumerable<BugAttachmentDto>> GetByBugIdAsync(int bugId)
        {
            var attachments = await _unitOfWork.BugAttachments.GetByBugIdAsync(bugId);
            return _mapper.Map<IEnumerable<BugAttachmentDto>>(attachments);
        }

        public async Task<BugAttachmentDto> AddAsync(BugAttachmentDto dto)
        {
            var entity = _mapper.Map<BugAttachment>(dto);
            await _unitOfWork.BugAttachments.AddAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<BugAttachmentDto>(entity);
        }

        public async Task<BugAttachmentDto> UpdateAsync(BugAttachmentDto dto)
        {
            var entity = await _unitOfWork.BugAttachments.GetByIdAsync(dto.Id);
            if (entity == null) return null;

            _mapper.Map(dto, entity);
            _unitOfWork.BugAttachments.UpdateAsync(entity);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<BugAttachmentDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.BugAttachments.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.BugAttachments.DeleteAsync(entity);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
