using AutoMapper;
using BRS.DAL.Models;
using BRS.BLL.DTOs.Project;

namespace BRS.BLL.Profiles
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<Project, ProjectDto>()
                .ForMember(dest => dest.ProjectStatusId,
                           opt => opt.MapFrom(src => src.ProjectStatusId));

            CreateMap<CreateProjectDto, Project>();
            CreateMap<Project, ProjectDto>()
             .ReverseMap();

        }
    }
}
