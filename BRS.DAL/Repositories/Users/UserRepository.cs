using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using BRS.DAL.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BRS.DAL.Interfaces.Users;

namespace BRS.DAL.Repositories.Users
{
    public class UserRepository(BRSDbContext context) : GenericRepository<User>(context), IUserRepository
    {
        //public override async Task<User?> GetByIdAsync(object id)
        //{
        //    return await _context.Users
        //        .Include(u => u.Role)
        //        .FirstOrDefaultAsync(u => u.Id == (int)id && !u.IsDeleted);
        //}
        public void Update(User user)
        {
            _context.Users.Update(user);
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role) 
                .SingleOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        //public async Task<IEnumerable<User>> GetUsersByRoleAsync(string roleType)
        //{
        //    return await _dbSet
        //        .Include(u => u.Role)
        //        .Where(u => u.Role.Type == roleType)
        //        .ToListAsync();
        //}

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId)
        {
            return await _dbSet
                .Include(u => u.Role)
                .Where(u => u.RoleId == roleId && !u.IsDeleted)
                .ToListAsync();
        }
        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email && !u.IsDeleted);
        }

        public async Task<bool> ChangePasswordAsync(int id, string newPassword)
        {
            var user = await GetByIdAsync(id);
            if (user == null || user.IsDeleted)
            {
                return false;
            }
            user.Password = newPassword;
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}