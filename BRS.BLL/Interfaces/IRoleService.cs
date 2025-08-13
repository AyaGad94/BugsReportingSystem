using BRS.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BRS.BLL.DTOs.Users;

namespace BRS.BLL.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(int id);
        Task<RoleDto> CreateRoleAsync(RoleDto dto);
        Task<bool> UpdateRoleAsync(RoleDto dto);
        Task<bool> DeleteRoleAsync(int id);

    }
}
