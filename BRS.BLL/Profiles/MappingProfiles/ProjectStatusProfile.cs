using AutoMapper;
using BRS.BLL.DTOs.Project;
using BRS.DAL.Models;

public class ProjectStatusProfile : Profile
{
    public ProjectStatusProfile()
    {
        CreateMap<ProjectStatus, ProjectStatusDto>().ReverseMap();
    }
}
