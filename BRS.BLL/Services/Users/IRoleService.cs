using BRS.BLL.DTOs.Users;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Users
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto> GetRoleByIdAsync(int id);
        Task<RoleDto> CreateRoleAsync(RoleDto roleDto);
        Task<bool> UpdateRoleAsync(RoleDto roleDto);
        Task<bool> DeleteRoleAsync(int id);
    }
}