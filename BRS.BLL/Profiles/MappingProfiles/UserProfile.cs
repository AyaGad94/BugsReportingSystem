using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // Mapping from Entity to DTO and back
        CreateMap<User, UserDto>().ReverseMap();

        // Prevent identity insert errors during creation
        CreateMap<UserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
