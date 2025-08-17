using AutoMapper;
using BRS.DAL.Models;
using BRS.BLL.DTOs.Project;

namespace BRS.BLL.Profiles.MappingProfiles
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<Project, ProjectDto>().ReverseMap();
            CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.ProjectStatusName, opt => opt.MapFrom(src => src.ProjectStatus.Name));
            CreateMap<CreateProjectDto, Project>()
            .ForMember(dest => dest.ProjectStatusId, opt => opt.Ignore());
            CreateMap<Project, ProjectDto>()
    .ForMember(dest => dest.ProjectStatusName,
               opt => opt.MapFrom(src => src.ProjectStatus.Name));
        }
    }
}
