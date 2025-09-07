using AutoMapper;
using BRS.BLL.DTOs.Stories;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class StoryProfile : Profile
    {
        public StoryProfile()
        {
            CreateMap<Story, StoryDto>().ReverseMap();
            //CreateMap<Story, StoryDto>()
            //    .ForMember(dest => dest.Tasks, opt => opt.MapFrom(src => src.Tasks))
            //    .ReverseMap();
            CreateMap<CreateStoryDto, Story>();
            CreateMap<Story, StoryStatusUpdateDto>().ReverseMap();
        }
    }
}
