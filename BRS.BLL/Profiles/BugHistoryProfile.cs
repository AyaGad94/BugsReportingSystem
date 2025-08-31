using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugHistoryProfile : Profile
    {
        public BugHistoryProfile()
        {
            CreateMap<BugHistory, BugHistoryDto>()
              .ForMember(dest => dest.ChangedByUsername,
               opt => opt.MapFrom(src => src.ChangedByUser.Username));

            CreateMap<BugHistoryDto, BugHistory>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())        
                .ForMember(dest => dest.ChangedByUser, opt => opt.Ignore());

   

        }
    }
}
