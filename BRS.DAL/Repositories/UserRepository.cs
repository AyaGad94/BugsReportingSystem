using BRS.DAL.Interfaces;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using BRS.DAL.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BRS.DAL.Interfaces.Users;

namespace BRS.DAL.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(string roleType)
        {
            return await _dbSet
                .Include(u => u.Role)
                .Where(u => u.Role.Type == roleType)
                .ToListAsync();
        }
    }
}
