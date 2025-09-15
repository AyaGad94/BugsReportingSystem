using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Bugs
{
    public class BugService : IBugService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly WebSocketConnectionManager _wsManager;
        private readonly INotificationService _notificationService;

        public BugService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
            _notificationService = notificationService;
        }
        public async Task<BugDto> CreateAsync(int projectId, BugCreateDto dto, int userId)
        {
            var bug = _mapper.Map<Bug>(dto);

            bug.ProjectId = projectId;
            bug.ReportedBy = userId;  // set automatically from claims
            bug.CreatedAt = DateTime.UtcNow;
           

            await _unitOfWork.Bugs.AddAsync(bug);
            await _unitOfWork.CompleteAsync();
            await _notificationService.AddAsync(userId,$" You reported Bug #{bug.Id}: {bug.Title}","BugReported",
            new { bugId = bug.Id, title = bug.Title });
            await _wsManager.SendMessageAsync($" Bug #{bug.Id} reported by {userId}: {bug.Title}");


            return _mapper.Map<BugDto>(bug);
        }

        public async Task<BugDto> UpdateAsync(int bugId, BugUpdateDto dto)
        {
            var bug = await _unitOfWork.Bugs.GetByIdAsync(bugId);
            if (bug == null)
                throw new Exception("Bug not found");
               _mapper.Map(dto, bug);
             var statusEntity = await _unitOfWork.BugStatuses
               .FirstOrDefaultAsync(s => s.Id == dto.StatusId);
            if (statusEntity == null)
                throw new Exception($"Invalid Status Id '{dto.StatusId}'");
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
      
        public async Task<IEnumerable<BugDto>> GetByStoryIdAsync(int storyId)
        {
            var story = await _unitOfWork.Stories.GetByIdAsync(storyId);
            if (story == null)
                throw new KeyNotFoundException($"Story with ID {storyId} not found.");

            // Get all bugs under this story
            var bugs = await _unitOfWork.Bugs.FindAsync(b => b.StoryId == storyId);

            if (!bugs.Any())
                return Enumerable.Empty<BugDto>();
            if (bugs.All(b => b.IsDeleted))
                throw new InvalidOperationException($"Bug related with  StoryID {storyId} is marked as deleted.");

            // Return only active (not deleted) bugs
            var activeBugs = bugs.Where(b => !b.IsDeleted);
            return _mapper.Map<IEnumerable<BugDto>>(activeBugs);
        }
    }
}
