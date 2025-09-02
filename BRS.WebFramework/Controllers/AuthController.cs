using AutoMapper;
using BRS.BLL.DTOs.Auth;
using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Channels;

namespace BRS.WebFramework.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IConfiguration config, IAuthService authService, IUserService userService, ITokenBlacklistService tokenBlacklistService, IMapper mapper) : ControllerBase
    {
        private readonly IConfiguration _config = config;
        private readonly IAuthService _authService = authService;
        private readonly IUserService _userService = userService;
        private readonly ITokenBlacklistService _tokenBlacklistService = tokenBlacklistService;
        private readonly IMapper _mapper = mapper;

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registeruserDto)
        {
            try
            {
                // Check if email already exists
                if (await _authService.EmailExistsAsync(registeruserDto.Email))
                    return BadRequest(new { message = "Email is already in use" });

                // Register new user
                var useId = await _authService.RegisterUserAsync(registeruserDto);

                // Get created user
                var userDto = await _userService.GetUserByIdAsync(useId.Id);
                if (userDto == null)
                    return StatusCode(500, new { message = "Error retrieving created user" });

                // Map DTO to entity for token generation
                var userEntity = _mapper.Map<User>(userDto);

                // Generate token
                var token = _authService.GenerateAccessToken(userEntity);
                var refreshToken = await _authService.GenerateRefreshTokenAsync(userEntity);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    UserId = userDto.Id,
                    Email = userDto.Email,
                    UserName = $"{userDto.FirstName} {userDto.LastName}",
                    Role_Id = userEntity.RoleId,
                    ExpiresAt = _authService.GetTokenExpirationDate(token)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            } 
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                var user = await _authService.AuthenticateAsync(loginDto.Email, loginDto.Password);

                if (user == null)
                    return Unauthorized(new { message = "Invalid email or password" });

                var token = _authService.GenerateAccessToken(user);
                var refreshToken = await _authService.GenerateRefreshTokenAsync(user);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    UserId = user.Id,
                    Email = user.Email,
                    UserName = $"{user.FirstName} {user.LastName}",
                    Role_Id = user.RoleId,
                    ExpiresAt = _authService.GetTokenExpirationDate(token)
                });
            }
             catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", details = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken(RefreshTokenDto refreshTokenDto)
        {
            var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);

            if (result == null)
                return Unauthorized(new { message = "Invalid / Expired Refresh Token" });

            return Ok(result);
        }

        [Authorize]
        [HttpPost("revoke")]
        public async Task<IActionResult> RevokeToken(RefreshTokenDto refreshTokenDto)
        {
            var result = await _authService.RevokeRefreshTokenAsync(refreshTokenDto.RefreshToken);

            if (!result)
                return BadRequest(new { message = "Token not found" });

            return Ok(new { message = "Token revoked successfully" });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshTokenDto? refreshTokenDto = null)
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            //Console.WriteLine($"[LOGOUT] Logging out user with token: {token.Substring(0, Math.Min(20, token.Length))}...");

            // Get token expiry from the JWT
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var expiry = jwtToken.ValidTo;
            //Console.WriteLine($"[LOGOUT] Token expiry: {expiry}");

            // Add access token to blacklist until its expiry
            _tokenBlacklistService.BlacklistToken(token, expiry);
            //Console.WriteLine($"[LOGOUT] Token added to blacklist");

            // Revoke refresh token if provided
            if (refreshTokenDto != null && !string.IsNullOrEmpty(refreshTokenDto.RefreshToken))
            {
                await _authService.RevokeRefreshTokenAsync(refreshTokenDto.RefreshToken);
            }
            return Ok(new { message = "Successfully logged out" });
        }
    }
}  
