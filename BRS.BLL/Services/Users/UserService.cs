using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.WebSockets;

namespace BRS.BLL.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly WebSocketConnectionManager _wsManager;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }
        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }
        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<UserDto>(user);
        }
        public async Task<bool> UpdateUserAsync(UserDto userDto, string? profilePicturePath)
        {
            var existingUser = await _unitOfWork.Users.GetByIdAsync(userDto.Id);
            if (existingUser == null) return false;

            _mapper.Map(userDto, existingUser);

            if (!string.IsNullOrEmpty(profilePicturePath))
            {
                existingUser.ProfilePicturePath = profilePicturePath;
            }

            _unitOfWork.Users.UpdateAsync(existingUser);
            return await _unitOfWork.CompleteAsync() > 0;

            if (await _unitOfWork.CompleteAsync() > 0)
            {
                await _wsManager.SendMessageAsync($" User '{existingUser.Username}' updated their profile.");
                return true;
            }
            return false;
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return false;
            _unitOfWork.Users.DeleteAsync(user);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}