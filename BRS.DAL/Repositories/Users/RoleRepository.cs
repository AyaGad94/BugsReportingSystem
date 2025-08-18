using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using BRS.DAL.Data;
using System.Threading.Tasks;
using BRS.DAL.Interfaces.Users;

namespace BRS.DAL.Repositories.Users
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(BRSDbContext context) : base(context) { }

        public async Task<Role?> GetRoleWithUsersAsync(int roleId)
        {
            return await _dbSet
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == roleId);
        }

        public async Task<bool> RoleTypeExistsAsync(string type)
        {
            return await _dbSet.AnyAsync(r => r.Type == type);
        }

        public async Task<Role?> GetByTypeAsync(string type)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.Type == type);
        }
    }
}
