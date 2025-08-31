using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BRS.BLL.DTOs.Tasks;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class TaskHistoryProfile : Profile
    {
        public TaskHistoryProfile()
        {
            CreateMap<TaskHistory, TaskHistoryDto>()
                .ForMember(dest => dest.OldUserName, opt => opt.MapFrom(src => src.OldUser != null ? src.OldUser.Username : null))
                .ForMember(dest => dest.NewUserName, opt => opt.MapFrom(src => src.NewUser != null ? src.NewUser.Username : null))
                .ForMember(dest => dest.ActionByUserName, opt => opt.MapFrom(src => src.ActionByUser != null ? src.ActionByUser.Username : null));
        }
    }
}