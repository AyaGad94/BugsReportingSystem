using AutoMapper;
using BRS.BLL.DTOs.Stories;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles.MappingProfiles
{
    public class StoryProfile : Profile
    {
        public StoryProfile()
        {
            CreateMap<Story, StoryDto>().ReverseMap();
            CreateMap<CreateStoryDto, Story>();
        }
    }
}
