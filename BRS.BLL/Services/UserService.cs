using BRS.BLL.DTOs;
using BRS.BLL.Interfaces;
using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                FirstName=u.FirstName,
                LastName=u.LastName,
                UserName=u.Username,
                Email = u.Email,
                RoleId = u.RoleId
            });
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                FirstName= user.FirstName,
                LastName= user.LastName,
                UserName= user.Username,
                Email = user.Email,
                Password = user.Password,
                RoleId = user.RoleId
            };
        }

        public async Task CreateAsync(UserDto dto)
        {
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Username = dto.UserName,
                Email = dto.Email,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(user);
        }

        public async Task UpdateAsync(int id, UserDto dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return;

            user.Username = dto.UserName;
            user.Email = dto.Email;
            user.RoleId = dto.RoleId;
            user.UpdatedAt = DateTime.UtcNow;

            _repo.Update(user);
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user != null)
                _repo.Delete(user);
        }
    }
}
