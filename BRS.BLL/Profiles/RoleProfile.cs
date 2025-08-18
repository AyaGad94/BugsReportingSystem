using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<RoleDto, Role>().ReverseMap();
            CreateMap<RoleDto, Role>();
        }
    }
}