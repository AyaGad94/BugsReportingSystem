//using AutoMapper;
//using BRS.BLL.DTOs.Bugs;
//using BRS.DAL.Models;
//using System.Linq;

//namespace BRS.BLL.Profiles
//{
//    public class BugCommentProfile : Profile
//    {
//        public BugCommentProfile()
//        {

//            CreateMap<BugComment, BugCommentDto>()
//                .ForMember(dest => dest.UserName, 
//                    opt => opt.MapFrom(src => src.User != null ? src.User.Username : string.Empty))
//                .ForMember(dest => dest.Replies,
//                    opt => opt.Condition(src => src.Replies != null && src.Replies.Any()))
//                .ForMember(dest => dest.Replies,
//                    opt => opt.MapFrom(src => src.Replies));


//            CreateMap<CreateBugCommentDto, BugComment>()
//                .ForMember(dest => dest.Id, opt => opt.Ignore())
//                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
//                .ForMember(dest => dest.Replies, opt => opt.Ignore())
//                .ForMember(dest => dest.User, opt => opt.Ignore()); // CreateBugCommentDto only has UserId
//        }
//    }
//}
using AutoMapper;
using BRS.BLL.DTOs.Bugs;
using BRS.DAL.Models;
using System.Linq;

namespace BRS.BLL.Profiles
{
    public class BugCommentProfile : Profile
    {
        public BugCommentProfile()
        {
            // Map BugComment -> BugCommentDto
            //CreateMap<BugComment, BugCommentDto>()
            //    .ForMember(dest => dest.UserName,
            //        opt => opt.MapFrom(src => src.User != null ? src.User.Username : string.Empty))
            //    .ForMember(dest => dest.Replies,
            //        opt => opt.Condition(src => src.Replies != null && src.Replies.Any()))
            //    .ForMember(dest => dest.Replies,
            //        opt => opt.MapFrom(src => src.Replies))
            //    .ForMember(dest => dest.Upvotes,
            //        opt => opt.MapFrom(src => src.Votes != null ? src.Votes.Count(v => v.IsUpvote) : 0))
            //    .ForMember(dest => dest.Downvotes,
            //        opt => opt.MapFrom(src => src.Votes != null ? src.Votes.Count(v => !v.IsUpvote) : 0));
            CreateMap<BugComment, BugCommentDto>()
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : string.Empty))
    .ForMember(dest => dest.Upvotes, opt => opt.MapFrom(src => src.Votes != null ? src.Votes.Count(v => v.IsUpvote) : 0))
    .ForMember(dest => dest.Downvotes, opt => opt.MapFrom(src => src.Votes != null ? src.Votes.Count(v => !v.IsUpvote) : 0))
    .ForMember(dest => dest.Replies, opt => opt.Condition(src => src.Replies != null && src.Replies.Any()))
    .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));
            // Map CreateBugCommentDto -> BugComment
            CreateMap<CreateBugCommentDto, BugComment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Replies, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore()) // CreateBugCommentDto only has UserId
                .ForMember(dest => dest.Votes, opt => opt.Ignore()); // prevent EF tracking issues
        }
    }
}
