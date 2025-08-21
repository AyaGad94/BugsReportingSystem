using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugProfile : Profile
    {
        public BugProfile()
        {
            
            CreateMap<BugCreateDto, Bug>()
    .ForMember(dest => dest.Status, opt => opt.Ignore()) 
    .ForMember(dest => dest.ExpectedResult, opt => opt.MapFrom(src => src.ExpectedResult))
    .ForMember(dest => dest.ActualResult, opt => opt.MapFrom(src => src.ActualResult));
            CreateMap<BugUpdateDto, Bug>()
    .ForMember(dest => dest.Status, opt => opt.Ignore())
    .ForMember(dest => dest.ExpectedResult, opt => opt.MapFrom(src => src.ExpectedResult))
    .ForMember(dest => dest.ActualResult, opt => opt.MapFrom(src => src.ActualResult));
            
            CreateMap<Bug, BugDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status!.Name));
        }
    }
}
