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
    public class RoleService :IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();

            return roles.Select(r => new RoleDto
            {
                RoleId = r.Id,
                Type = r.Type,
                Description = r.Description
            });
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return null;

            return new RoleDto
            {
                RoleId = role.Id,
                Type = role.Type,
                Description = role.Description
            };
        }

        public async Task CreateAsync(RoleDto dto)
        {
            var role = new Role
            {
                Type = dto.Type,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _roleRepository.AddAsync(role);
        }

        public async Task UpdateAsync(int id, RoleDto dto)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null) return;

            role.Type = dto.Type;
            role.Description = dto.Description;

            _roleRepository.Update(role);
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role != null)
                _roleRepository.Delete(role);
        }
    }
}
