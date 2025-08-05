
using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.BLL.DTOs.ProjectStatus;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Entity ➜ ReadDto
            CreateMap<Project, ProjectReadDto>()
                .ForMember(dest => dest.ProjectStatusName, opt => opt.MapFrom(src => src.ProjectStatus!.Name));

            // CreateDto ➜ Entity
            CreateMap<ProjectCreateDto, Project>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => "System"))
                .ForMember(dest => dest.ProjectStatusId, opt => opt.Ignore()); // You will set it in service

            // UpdateDto ➜ Entity
            CreateMap<ProjectUpdateDto, Project>()
                .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => "System"));

            // Entity ➜ ReadDto for ProjectStatus
            CreateMap<ProjectStatus, ProjectStatusReadDto>();

            // Optional: Full Project Details
            CreateMap<Project, ProjectDetailsDto>();
        }
    }
}
