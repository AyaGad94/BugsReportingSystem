using AutoMapper;
using BRS.BLL.DTOs.Stories;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Stories
{
    public class StoryService : IStoryService
    {
        private readonly IStoryRepository _storyRepository;
        private readonly IMapper _mapper;

        public StoryService(IStoryRepository storyRepository, IMapper mapper)
        {
            _storyRepository = storyRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StoryDto>> GetAllAsync()
        {
            var stories = await _storyRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<StoryDto>>(stories);
        }

        public async Task<StoryDto?> GetByIdAsync(int id)
        {
            var story = await _storyRepository.GetByIdAsync(id);
            return story == null ? null : _mapper.Map<StoryDto>(story);
        }

        public async Task<IEnumerable<StoryDto>> GetAllWithDetailsAsync()
        {
            var stories = await _storyRepository.GetQueryable()
                .Include(s => s.Project)
                .Include(s => s.Status)
                .ToListAsync();

            return _mapper.Map<IEnumerable<StoryDto>>(stories);
        }

        public async Task<StoryDto?> GetByIdWithDetailsAsync(int id)
        {
            var story = await _storyRepository.GetQueryable()
                .Include(s => s.Project)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(s => s.Id == id);

            return story == null ? null : _mapper.Map<StoryDto>(story);
        }

        public async Task<StoryDto> CreateAsync(CreateStoryDto createStoryDto)
        {
            var story = _mapper.Map<Story>(createStoryDto);
            await _storyRepository.AddAsync(story);
            await _storyRepository.SaveChangesAsync();
            return _mapper.Map<StoryDto>(story);
        }

        public async Task<bool> UpdateAsync(int id, CreateStoryDto updateStoryDto)
        {
            var existingStory = await _storyRepository.GetByIdAsync(id);
            if (existingStory == null) return false;

            _mapper.Map(updateStoryDto, existingStory);
            _storyRepository.Update(existingStory);
            await _storyRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var story = await _storyRepository.GetByIdAsync(id);
            if (story == null) return false;

            _storyRepository.Delete(story);
            await _storyRepository.SaveChangesAsync();
            return true;
        }
    }
}
