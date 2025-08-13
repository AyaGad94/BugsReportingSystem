using AutoMapper;
using BRS.DAL.Models;
using BRS.BLL.DTOs.Tasks;

namespace BRS.BLL.Profiles.MappingProfiles
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskEntity, TaskDto>().ReverseMap();
            CreateMap<TaskEntity, TaskCreateDto>().ReverseMap();
            CreateMap<TaskEntity, TaskUpdateDto>().ReverseMap();
        }
    }
}
