using AutoMapper;
using BRS.BLL.DTOs.Stories;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Models;
using BRS.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Stories
{
    public class StoryService : IStoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StoryDto>> GetAllAsync()
        {
            var stories = await _unitOfWork.Stories.GetAllAsync();
            return _mapper.Map<IEnumerable<StoryDto>>(stories);
        }

        public async Task<StoryDto?> GetByIdAsync(int id)
        {
            var story = await _unitOfWork.Stories.GetByIdAsync(id);
            return story == null ? null : _mapper.Map<StoryDto>(story);
        }

        public async Task<IEnumerable<StoryDto>> GetAllWithDetailsAsync()
        {
            var stories = await _unitOfWork.Stories.GetQueryable()
                .Include(s => s.Project)
                .Include(s => s.Status)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StoryDto>>(stories);
        }

        public async Task<StoryDto?> GetByIdWithDetailsAsync(int id)
        {
            var story = await _unitOfWork.Stories.GetQueryable()
                .Include(s => s.Project)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(s => s.Id == id);

            return story == null ? null : _mapper.Map<StoryDto>(story);
        }

        public async Task<StoryDto> CreateAsync(CreateStoryDto createStoryDto)
        {
            var story = _mapper.Map<Story>(createStoryDto);
            await _unitOfWork.Stories.AddAsync(story);
            await _unitOfWork.Stories.SaveChangesAsync();
            return _mapper.Map<StoryDto>(story);
        }

        public async Task<bool> UpdateAsync(int id, CreateStoryDto updateStoryDto)
        {
            var existingStory = await _unitOfWork.Stories.GetByIdAsync(id);
            if (existingStory == null) return false;

            _mapper.Map(updateStoryDto, existingStory);
            _unitOfWork.Stories.UpdateAsync(existingStory);
            await _unitOfWork.Stories.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var story = await _unitOfWork.Stories.GetByIdAsync(id);
            if (story == null) return false;

            _unitOfWork.Stories.DeleteAsync(story);
            await _unitOfWork.Stories.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<StoryDto>> GetStoriesByProjectIdAsync(int projectId)
        {
            var stories = await _unitOfWork.Stories.GetStoriesByProjectIdAsync(projectId);
            return _mapper.Map<IEnumerable<StoryDto>>(stories);
        }
        public async Task<bool> UpdateStoryStatusAsync(StoryStatusUpdateDto dto)
        {
            var existingStory = await _unitOfWork.Stories.GetByIdAsync(dto.StoryId);
            if (existingStory == null)
            {
                return false;
            }
            existingStory.StatusId = dto.StatusId;
            _unitOfWork.Stories.UpdateAsync(existingStory);
            await _unitOfWork.Stories.SaveChangesAsync();
            return true;
        }
    }
}
