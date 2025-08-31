using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugService : IBugService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly WebSocketConnectionManager _wsManager;

        public BugService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
        }


        public async Task<BugDto> CreateAsync(int projectId, BugCreateDto dto, IEnumerable<IFormFile>? attachments)
        {
            var bug = _mapper.Map<Bug>(dto);
            bug.ProjectId = projectId;

            var statusEntity = await _unitOfWork.BugStatuses.FirstOrDefaultAsync(s => s.Name == dto.Status);
            if (statusEntity == null)
                throw new Exception($"Invalid Status '{dto.Status}'");

            bug.StatusId = statusEntity.Id;

            await _unitOfWork.Bugs.AddAsync(bug);
            await _unitOfWork.SaveChangesAsync();

           
            if (attachments != null && attachments.Any())
            {
                var rootFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "bugs", bug.Id.ToString());
                Directory.CreateDirectory(rootFolder);

                foreach (var file in attachments.Where(f => f.Length > 0))
                {
                    var safeFileName = Path.GetFileName(file.FileName);
                    var fullPath = Path.Combine(rootFolder, safeFileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var relativePath = Path.Combine("uploads", "bugs", bug.Id.ToString(), safeFileName)
                                        .Replace("\\", "/");

                    var attachment = new BugAttachment
                    {
                        BugId = bug.Id,
                        FileName = safeFileName,
                        FilePath = "/" + relativePath,
                        FileType = file.ContentType ?? "application/octet-stream",
                        FileSize = (int)file.Length
                    };

                    await _unitOfWork.BugAttachments.AddAsync(attachment);
                }

                await _unitOfWork.SaveChangesAsync();

                var assignedUser = await _unitOfWork.Users.GetByIdAsync(bug.AssignedTo);
                if (assignedUser != null)
                {
                    var message = $" {assignedUser.Username} was assigned to Bug #{bug.Id}: {bug.Title}";
                    await _wsManager.SendMessageAsync(message);
                }

            }

            return _mapper.Map<BugDto>(bug);
        }

        
        public async Task<BugDto> UpdateAsync(int bugId, BugUpdateDto dto)
        {
            var bug = await _unitOfWork.Bugs.GetByIdAsync(bugId);
            if (bug == null)
                throw new Exception("Bug not found");

            
            _mapper.Map(dto, bug);
            var statusEntity = await _unitOfWork.BugStatuses.FirstOrDefaultAsync(s => s.Name == dto.Status);
            if (statusEntity == null)
                throw new Exception($"Invalid Status '{dto.Status}'");

            bug.StatusId = statusEntity.Id;

            _unitOfWork.Bugs.Update(bug);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BugDto>(bug);
        }
        public async Task<BugDto> GetByIdAsync(int bugId)
        {
            var bug = await _unitOfWork.Bugs.GetByIdAsync(bugId);
            return _mapper.Map<BugDto>(bug);
        }

        public async Task<IEnumerable<BugDto>> GetAllAsync()
        {
            var bugs = await _unitOfWork.Bugs.GetAllAsync();
            return _mapper.Map<IEnumerable<BugDto>>(bugs);
        }

        public async Task<bool> DeleteAsync(int bugId)
        {
            var bug = await _unitOfWork.Bugs.GetByIdAsync(bugId);
            if (bug == null) return false;

            _unitOfWork.Bugs.Delete(bug);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
