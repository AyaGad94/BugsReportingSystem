using BRS.BLL.DTOs.Auth;
using BRS.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Interfaces
{
    public interface IAuthService
    {
        Task UpdatePreferredLanguageAsync(int userId, string lang);
        // Authentication
        Task<User> RegisterUserAsync(RegisterDto registerDto);
        Task<bool> EmailExistsAsync(string email);
        Task<User?> AuthenticateAsync(string email, string password);
        Task<bool> ChangePasswordAsync(int id, ChangePasswordDto changePasswordDto);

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

        //Token Clean up Service
        // Task ExecuteAsync(CancellationToken stoppingToken);
    }
}
