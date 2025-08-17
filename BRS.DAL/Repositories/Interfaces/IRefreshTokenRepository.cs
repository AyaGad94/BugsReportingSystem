using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Repositories.Interfaces
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(int userId);
        Task<IEnumerable<RefreshToken>> GetNotRevokedTokenbyUserIdAsync(int userId);
        Task<IEnumerable<RefreshToken>> GetExpiredTokensAsync();
    }
}
