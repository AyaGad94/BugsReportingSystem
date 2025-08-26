//using AutoMapper;
//using BRS.BLL.DTOs.Project;
//using BRS.BLL.DTOs.ProjectMember;
//using BRS.DAL.Models;

//namespace BRS.BLL.Profiles
//{
//    public class ProjectMemberProfile : Profile
//    {
//        public ProjectMemberProfile()
//        {
//            CreateMap<ProjectMember, ProjectMemberDto>()
//                .ForMember(dest => dest.ProjectName,
//                           opt => opt.MapFrom(src => src.Project.Name))
//                .ForMember(dest => dest.UserName,
//                           opt => opt.MapFrom(src => src.User.Username));

//            CreateMap<ProjectMemberCreateDto, ProjectMember>();
//            CreateMap<User, ProjectMemberUserDto>()
//                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type))
//                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role.Id));

//            //CreateMap<ProjectMember, ProjectMemberDto>()
//            // .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
//            // .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Username));
//            CreateMap<ProjectMember, ProjectMemberUserDto>()
//    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id))
//    .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
//    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
//    .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type))
//    .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role.Id));

//            CreateMap<ProjectMemberDto, ProjectMember>();

//        }

//    }
//}
using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectMember;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class ProjectMemberProfile : Profile
    {
        public ProjectMemberProfile()
        {
            // ProjectMember -> ProjectMemberDto
            CreateMap<ProjectMember, ProjectMemberDto>()
                .ForMember(dest => dest.ProjectName,
                           opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.UserName,
                           opt => opt.MapFrom(src => src.User.Username));

            // ProjectMemberCreateDto -> ProjectMember
            CreateMap<ProjectMemberCreateDto, ProjectMember>();

            // User -> ProjectMemberUserDto (if mapping directly from User)
            CreateMap<User, ProjectMemberUserDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type))
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role.Id));

            ////  ProjectMember -> ProjectMemberUserDto (used in your endpoint)
            //CreateMap<ProjectMember, ProjectMemberUserDto>()
            //    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id))
            //    .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
            //    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
            //    .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type))
            //    .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Role.Id));
            CreateMap<ProjectMember, ProjectMemberUserDto>()
    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id))
    .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
    .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.User.Role.Type)) // 👈 through User
    .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.User.Role.Id));
            // ProjectMemberDto -> ProjectMember
            CreateMap<ProjectMemberDto, ProjectMember>();
        }
    }
}
