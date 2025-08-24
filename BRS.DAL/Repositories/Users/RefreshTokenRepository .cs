using BRS.DAL.Data;
using BRS.DAL.Interfaces.Users;
using BRS.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Users
{
    public class RefreshTokenRepository(BRSDbContext context) : GenericRepository<RefreshToken>(context), IRefreshTokenRepository
    {
        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _dbSet
                .Include(rt => rt.User)
                    .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(rt => rt.Token == token);
        }
        public async Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiryDate > DateTime.UtcNow)
                .ToListAsync();
        }
        public async Task<IEnumerable<RefreshToken>> GetNotRevokedTokenbyUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(rt => rt.UserId == userId && !rt.IsRevoked)
                .ToListAsync();
        }
        public async Task<IEnumerable<RefreshToken>> GetExpiredTokensAsync()
        {
            return await _dbSet
                .Where(rt => rt.ExpiryDate < DateTime.UtcNow)
                .ToListAsync();
        }
    }
}
