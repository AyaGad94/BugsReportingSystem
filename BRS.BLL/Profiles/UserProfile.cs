using AutoMapper;
using BRS.BLL.DTOs.Auth;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;

namespace BRS.BLL.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // RegisterDto -> User mapping
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RoleId, opt => opt.Ignore()) // Let the service handle this
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.RefreshTokens, opt => opt.Ignore());

            // User -> UserDto mapping
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Type));

            // UserDto -> User mapping (for reverse operations)
            CreateMap<UserDto, User>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.RefreshTokens, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

            //// Mapping from Entity to DTO and back
            //CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserUpdateDto, User>()
                .ForMember(dest => dest.RoleId, opt => opt.Ignore());

        }
    }
}