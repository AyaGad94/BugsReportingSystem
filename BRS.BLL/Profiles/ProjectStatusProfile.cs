using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class ProjectStatusProfile : Profile
    {
        public ProjectStatusProfile()
        {
            CreateMap<ProjectStatus, ProjectStatusDto>().ReverseMap();
        }
    }
}
