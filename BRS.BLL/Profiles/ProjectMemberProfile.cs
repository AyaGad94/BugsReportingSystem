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
            CreateMap<ProjectMember, ProjectMemberDto>()
                .ForMember(dest => dest.ProjectName,
                           opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.UserName,
                           opt => opt.MapFrom(src => src.User.Username));

            CreateMap<ProjectMemberCreateDto, ProjectMember>();
            CreateMap<User, ProjectMemberUserDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type));

            CreateMap<ProjectMember, ProjectMemberDto>()
             .ForMember(dest => dest.ProjectName, opt => opt.MapFrom(src => src.Project.Name))
             .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Username));

            CreateMap<ProjectMemberDto, ProjectMember>();

        }

    }
}
