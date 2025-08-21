using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface ITokenBlacklistService
    {

        // TokenBlacklistService
        void BlacklistToken(string token, DateTime expiry);
        bool IsBlacklisted(string token);
        void CleanupExpiredTokens();
    }
}
