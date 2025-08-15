using BRS.DAL.Models;
using BRS.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Implements
{
    public class UserRepository(BRSDbContext context) : GenericRepository<User>(context), IUserRepository
    {
        public override async Task<User?> GetByIdAsync(object id)
        {
            return await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Id == (int)id && !u.IsDeleted);
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .SingleOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }
        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email && !u.IsDeleted);
        }
    }
}
