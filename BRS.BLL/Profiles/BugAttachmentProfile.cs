using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class BugAttachmentProfile : Profile
    {
        public BugAttachmentProfile()
        {
            CreateMap<BugAttachmentDto, BugAttachment>().ReverseMap();
        }
    }
}
