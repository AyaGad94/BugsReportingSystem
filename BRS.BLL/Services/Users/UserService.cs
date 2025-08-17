using AutoMapper;
using BRS.BLL.DTOs.Users;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using BRS.BLL.Interfaces;

namespace BRS.BLL.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return _mapper.Map<UserDto>(user);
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

            _unitOfWork.Users.Update(existingUser);
            return await _unitOfWork.CompleteAsync() > 0;
        }




        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null) return false;
            _unitOfWork.Users.Delete(user);
            return await _unitOfWork.CompleteAsync() > 0;
        }
    }
}
