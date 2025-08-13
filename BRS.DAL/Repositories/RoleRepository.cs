using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BRS.DAL.Data;

namespace BRS.DAL.Repositories
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(BDSDbContext context) : base(context) { }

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
    }
}
