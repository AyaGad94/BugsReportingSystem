using BRS.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetByIdAsync(int id);
        Task CreateAsync(RoleDto dto);
        Task UpdateAsync(int id, RoleDto dto);
        Task DeleteAsync(int id);
    }
}
