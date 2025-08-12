using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserDto>().ReverseMap();
    }
}
