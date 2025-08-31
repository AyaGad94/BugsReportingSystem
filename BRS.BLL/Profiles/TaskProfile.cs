using AutoMapper;
using BRS.DAL.Models;
using BRS.BLL.DTOs.Tasks;

namespace BRS.BLL.Profiles
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskEntity, TaskDto>().ReverseMap();
            CreateMap<TaskEntity, TaskCreateDto>().ReverseMap();
            CreateMap<TaskEntity, TaskUpdateDto>().ReverseMap();
            CreateMap<TaskEntity, TaskStatusUpdateDto>().ReverseMap();
        }
    }
}
