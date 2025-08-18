using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Interfaces.Users
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        Task<Role?> GetRoleWithUsersAsync(int roleId);
        Task<bool> RoleTypeExistsAsync(string type);
        Task<Role?> GetByTypeAsync(string type);
    }
}
