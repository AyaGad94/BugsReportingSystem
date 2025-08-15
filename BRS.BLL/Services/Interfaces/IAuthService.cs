using BRS.BLL.DTOs.Auth;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        // Authentication
        Task<User> RegisterUserAsync(RegisterDto registerDto);
        Task<bool> EmailExistsAsync(string email);
        Task<User?> AuthenticateAsync(string email, string password);
     
        // JWT Service
        string GenerateAccessToken(User user);
        DateTime GetTokenExpirationDate(string token);
        bool IsTokenExpired(string token);

        // RefreshTokenService
        string GenerateRefreshToken();
        Task<string> GenerateRefreshTokenAsync(User user);
        Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);
        Task CleanupExpiredTokensAsync();
        Task<bool> IsRefreshTokenExpiredAsync(string refreshToken);
        Task<object?> GetRefreshTokenDetailsAsync(string refreshToken);
        Task<IEnumerable<object>> GetActiveRefreshTokensForUserAsync(int userId);

        // Refresh Token Business Logic Methods
        Task<bool> RevokeAllUserTokensAsync(int userId);
        //Task<bool> RevokeTokenAsync(string token);
        //Task<bool> IsTokenRevokedAsync(string refreshToken);
        //Task<bool> IsTokenUsedAsync(string refreshToken);

        // TokenBlacklistService
        void BlacklistToken(string token, DateTime expiry);
        bool IsBlacklisted(string token);
        void CleanupExpiredTokens();


        //Token Clean up Service
        // Task ExecuteAsync(CancellationToken stoppingToken);
    }
}
