using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.WebSockets;
using BRS.BLL.Services.Notifications;

namespace BRS.BLL.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly WebSocketConnectionManager _wsManager;
        private readonly INotificationService _notificationService;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, WebSocketConnectionManager wsManager, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _wsManager = wsManager;
            _notificationService = notificationService;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            //return _mapper.Map<IEnumerable<UserDto>>(users);
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);

            // Set RoleName for each user
            foreach (var userDto in userDtos)
            {
                var role = await _unitOfWork.Roles.GetByIdAsync(userDto.RoleId);
                userDto.RoleName = role?.Type ?? "Unknown";
            }

            return userDtos;
        }
        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            //return user != null ? _mapper.Map<UserDto>(user) : null;
            if (user == null) return null;

            var userDto = _mapper.Map<UserDto>(user);

            // Set RoleName
            var role = await _unitOfWork.Roles.GetByIdAsync(userDto.RoleId);
            userDto.RoleName = role?.Type ?? "Unknown";

            return userDto;
        }
        public async Task<UserDto> CreateUserAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<UserDto>(user);
        }
        public async Task<bool> UpdateUserAsync(UserUpdateDto userDto)

        {
            var existingUser = await _unitOfWork.Users.GetByIdAsync(userDto.Id);
            if (existingUser == null) return false;

            existingUser.Username = userDto.Username;
            existingUser.Email = userDto.Email;

            if (!string.IsNullOrEmpty(userDto.ProfilePicturePath))
            {
                existingUser.ProfilePicturePath = userDto.ProfilePicturePath;
            }

            _unitOfWork.Users.UpdateAsync(existingUser);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success)
            {
                var message = $" Your profile was updated.";
                await _notificationService.AddAsync(
                    existingUser.Id,
                    message,
                    "ProfileUpdated",
                    new { userId = existingUser.Id, username = existingUser.Username }
                );

                await _wsManager.SendMessageAsync(message); 
            }


            if (success)
            {
                await _wsManager.SendMessageAsync($"+ {existingUser.Username} updated their profile.");
            }

            return success;


        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return false;
            _unitOfWork.Users.DeleteAsync(user);
            return await _unitOfWork.CompleteAsync() > 0;
        }

        public async Task<bool> ChangeUserRoleAsync(int userId, int newRoleId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            // Verify the new role exists
            var role = await _unitOfWork.Roles.GetByIdAsync(newRoleId);
            if (role == null) return false;

            user.RoleId = newRoleId;
            user.TokenVersion += 1;
            _unitOfWork.Users.UpdateAsync(user);
            var success = await _unitOfWork.CompleteAsync() > 0;

            if (success)
            {
                var updatedUser = await _unitOfWork.Users.GetByIdAsync(userId);
                var newRole = await _unitOfWork.Roles.GetByIdAsync(newRoleId);

                if (updatedUser != null && newRole != null)
                {
                    var message = $"{updatedUser.Username}'s role was changed to {newRole.Type}";
                    await _wsManager.SendMessageAsync(message);
                }
            }

            return success;

        }
        public async Task<bool> UpdatePreferredLanguageAsync(int userId, string lang)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.PreferredLanguage = lang;
            _unitOfWork.Users.UpdateAsync(user);

            return await _unitOfWork.CompleteAsync() > 0;
        }
        //public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(int roleId)
        //{
        //    var users = await _unitOfWork.Users.GetUsersByRoleAsync(roleId);
        //    var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);

        //    // Set RoleName for each user
        //    foreach (var userDto in userDtos)
        //    {
        //        var role = await _unitOfWork.Roles.GetByIdAsync(userDto.RoleId);
        //        userDto.RoleName = role?.Type ?? "Unknown";
        //    }

        //    return userDtos;
        //}
    }
}