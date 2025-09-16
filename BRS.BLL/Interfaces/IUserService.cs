using BRS.BLL.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Auth;
using BRS.DAL.Models;

namespace BRS.BLL.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> CreateUserAsync(UserDto dto);
        Task<bool> UpdateUserAsync(UserUpdateDto userDto);

        Task<bool> DeleteUserAsync(int id);
        Task<bool> ChangeUserRoleAsync(int userId, int newRoleId);
        Task<bool> UpdatePreferredLanguageAsync(int userId, string lang);
    }
}