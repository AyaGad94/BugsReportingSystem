using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class RoleProfile : Profile
    {
        public RoleProfile()
        {
            CreateMap<Role, RoleDto>()
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Id));

            CreateMap<RoleDto, Role>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.RoleId));
        }
    }
}