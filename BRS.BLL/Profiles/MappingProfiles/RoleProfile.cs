using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

public class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<Role, RoleDto>().ReverseMap();
    }
}