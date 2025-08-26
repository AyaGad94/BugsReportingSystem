using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugCommentProfile : Profile
    {
        public BugCommentProfile()
        {
            CreateMap<BugComment, BugCommentDto>().ReverseMap();
            CreateMap<CreateBugCommentDto, BugComment>();
        }
    }
}
