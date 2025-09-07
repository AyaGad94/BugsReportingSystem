using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugProfile : Profile
    {
        public BugProfile()
        {
            CreateMap<Bug, BugDto>().ReverseMap();
            CreateMap<Bug, BugCreateDto>().ReverseMap();
            CreateMap<Bug, BugUpdateDto>().ReverseMap();
        }
    }
}
