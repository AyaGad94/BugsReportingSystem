using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugHistoryProfile : Profile
    {
        public BugHistoryProfile()
        {
            CreateMap<BugHistory, BugHistoryDto>().ReverseMap();
        }
    }
}
