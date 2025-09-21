using AutoMapper;
using BRS.BLL.DTOs.Auth;
using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using BRS.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AuthService(IConfiguration configuration, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task UpdatePreferredLanguageAsync(int userId, string lang)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            user.PreferredLanguage = lang;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
        }
        ///*** Authentication ***///
        public async Task<User> RegisterUserAsync(RegisterDto registerDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var user = _mapper.Map<User>(registerDto);
                user.Password = HashPassword(registerDto.Password);

                // Get the default "User" role dynamically instead of hardcoding ID
                var defaultRole = await _unitOfWork.Roles.GetByTypeAsync("Developer");
                if (defaultRole == null)
                {
                    throw new InvalidOperationException("Default 'Developer' role not found in the database. Please ensure roles are properly seeded.");
                }
                user.RoleId = defaultRole.Id;

                var addedUser = await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
                return addedUser;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _unitOfWork.Users.IsEmailExistsAsync(email);
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(email);
            if (user == null)
                return null;

            // Hash the provided password and compare with stored hash
            if (!VerifyPasswordHash(password, user.Password))
                return null;

            return user;
        }

        public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto changePasswordDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw new KeyNotFoundException("User not found.");
                }
                // Verify current password
                if (!VerifyPasswordHash(changePasswordDto.OldPassword, user.Password))
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw new UnauthorizedAccessException("Current password is incorrect.");
                }
                // Hash the new password and update
                user.Password = HashPassword(changePasswordDto.NewPassword);
                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        ///*** Password Hashing and Verification ***///
        private string HashPassword(string password)
        {
            // Read more -> SHA256 / BCrypt / Argon2 Algorithms
            var hashedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPasswordHash(string password, string storedHash)
        {
            string hashedPassword = HashPassword(password);
            return hashedPassword == storedHash;
        }

        ///*** Access Token Service ***///
        public string GenerateAccessToken(User user)
        {
            SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Determine user language (fallback to "en")
            var lang = string.IsNullOrWhiteSpace(user.PreferredLanguage) ? "en" : user.PreferredLanguage;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.RoleId.ToString()),
                new Claim("token_version", user.TokenVersion.ToString()),
                new Claim("lang", lang) // user language claim
            };

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:ExpiryInMinutes"])),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public DateTime GetTokenExpirationDate(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
            {
                throw new ArgumentException("Invalid JWT token format.", nameof(token));
            }
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ValidTo;
        }

        public bool IsTokenExpired(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(token))
                {
                    return true;
                }

                var jwtToken = handler.ReadJwtToken(token);
                var currentTime = DateTime.UtcNow;
                var isExpired = currentTime >= jwtToken.ValidTo;

                return isExpired;
            }
            catch (Exception)
            {
                return true;
            }
        }

        ///*** Refresh Token Service ***///
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<string> GenerateRefreshTokenAsync(User user)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                await RevokeAllUserTokensAsync(user.Id);

                // Create new refresh token entity
                var refreshToken = new RefreshToken
                {
                    Id = Guid.NewGuid().ToString(),
                    Token = GenerateRefreshToken(),
                    UserId = user.Id,
                    ExpiryDate = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["Jwt:RefreshTokenExpiryInDays"])),
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
                return refreshToken.Token;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var existingToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);
                if (existingToken == null || existingToken.IsRevoked || existingToken.IsExpired || existingToken.IsUsed)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return null; // Invalid or expired refresh token
                }

                var newAccessTokenString = GenerateAccessToken(existingToken.User);
                var newRefreshTokenString = GenerateRefreshToken();

                existingToken.IsUsed = true; // the old token is now used
                existingToken.IsRevoked = true;
                existingToken.ReplacedByToken = newRefreshTokenString;

                var newRefreshToken = new RefreshToken
                {
                    Id = Guid.NewGuid().ToString(),
                    Token = newRefreshTokenString,
                    UserId = existingToken.UserId,
                    ExpiryDate = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["Jwt:RefreshTokenExpiryInDays"])),
                    CreatedDate = DateTime.UtcNow
                };

                // Update old token and create new one
                await _unitOfWork.RefreshTokens.UpdateAsync(existingToken);
                await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return new AuthResponseDto
                {
                    Token = newAccessTokenString,
                    RefreshToken = newRefreshTokenString,
                    UserId = existingToken.User.Id,
                    Email = existingToken.User.Email,
                    UserName = $"{existingToken.User.FirstName} {existingToken.User.LastName}",
                    Role_Id = existingToken.User.RoleId,
                    ExpiresAt = GetTokenExpirationDate(newAccessTokenString)
                };
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var RToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);
                if (RToken == null)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return false;
                }

                RToken.IsRevoked = true;
                RToken.RevokedDate = DateTime.UtcNow;
                RToken.ReasonRevoked = "Token revoked";

                await _unitOfWork.RefreshTokens.UpdateAsync(RToken);
                await _unitOfWork.SaveChangesAsync();

                await _unitOfWork.CommitTransactionAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                return false;
            }
        }

        public async Task CleanupExpiredTokensAsync()
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var expiredTokens = await _unitOfWork.RefreshTokens.GetExpiredTokensAsync();

                if (expiredTokens.Any())
                {
                    foreach (var token in expiredTokens)
                    {
                        await _unitOfWork.RefreshTokens.DeleteAsync(token);
                    }

                    await _unitOfWork.SaveChangesAsync();
                }

                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<bool> IsRefreshTokenExpiredAsync(string refreshToken)
        {
            var existingToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);
            if (existingToken == null)
                return true;

            return existingToken.IsExpired;
        }

        public async Task<object?> GetRefreshTokenDetailsAsync(string refreshToken)
        {
            var existingToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(refreshToken);
            if (existingToken == null)
                return null;

            return new
            {
                id = existingToken.Id,
                userId = existingToken.UserId,
                expiryDate = existingToken.ExpiryDate,
                isExpired = existingToken.IsExpired,
                isUsed = existingToken.IsUsed,
                isRevoked = existingToken.IsRevoked,
                createdDate = existingToken.CreatedDate,
                revokedDate = existingToken.RevokedDate,
                replacedByToken = existingToken.ReplacedByToken
            };
        }

        public async Task<IEnumerable<object>> GetActiveRefreshTokensForUserAsync(int userId)
        {
            var activeTokens = await _unitOfWork.RefreshTokens.GetActiveTokensByUserIdAsync(userId);

            return activeTokens.Select(token => new
            {
                id = token.Id,
                token = token.Token,
                userId = token.UserId,
                expiryDate = token.ExpiryDate,
                isExpired = token.IsExpired,
                isUsed = token.IsUsed,
                isRevoked = token.IsRevoked,
                createdDate = token.CreatedDate,
                replacedByToken = token.ReplacedByToken
            });
        }

        ///*** Refresh Token Business Logic Methods ***///
        public async Task<bool> RevokeAllUserTokensAsync(int userId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var userTokens = await _unitOfWork.RefreshTokens.GetNotRevokedTokenbyUserIdAsync(userId);

                foreach (var token in userTokens)
                {
                    token.IsRevoked = true;
                    token.RevokedDate = DateTime.UtcNow;
                    token.ReasonRevoked = "All tokens revoked";
                    await _unitOfWork.RefreshTokens.UpdateAsync(token);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                return false;
            }
        }
    }
}
