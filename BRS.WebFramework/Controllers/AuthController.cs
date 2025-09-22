using AutoMapper;
using BRS.BLL.DTOs.Auth;
using BRS.BLL.Interfaces;
using BRS.DAL.Models;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;

namespace BRS.WebFramework.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IConfiguration _config;
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly ITokenBlacklistService _tokenBlacklistService;
        private readonly IMapper _mapper;

        public AuthController(
            IConfiguration config,
            IAuthService authService,
            IUserService userService,
            ITokenBlacklistService tokenBlacklistService,
            IMapper mapper,
            IStringLocalizer<SharedResource> localizer
        ) : base(localizer)
        {
            _config = config;
            _authService = authService;
            _userService = userService;
            _tokenBlacklistService = tokenBlacklistService;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registeruserDto)
        {
            try
            {
                if (await _authService.EmailExistsAsync(registeruserDto.Email))
                    return LocalizedResponse<AuthResponseDto?>(null, "EmailInUse", "EmailInUse");

                var useId = await _authService.RegisterUserAsync(registeruserDto);
                var userDto = await _userService.GetUserByIdAsync(useId.Id);
                if (userDto == null)
                    return LocalizedResponse<AuthResponseDto?>(null, "UserCreationFailed", "UserCreationFailed");

                var userEntity = _mapper.Map<User>(userDto);
                var lang = userEntity.PreferredLanguage ?? "en";
                var token = _authService.GenerateAccessToken(userEntity);
                var refreshToken = await _authService.GenerateRefreshTokenAsync(userEntity);

                var response = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    UserId = userDto.Id,
                    Email = userDto.Email,
                    UserName = $"{userDto.FirstName} {userDto.LastName}",
                    Role_Id = userEntity.RoleId,
                    ExpiresAt = _authService.GetTokenExpirationDate(token),
                    PreferredLang = lang 
                };

                return LocalizedResponse(response, "RegisterSuccess", "RegisterFailed");
            }
            catch (Exception ex)
            {
                return LocalizedResponse<AuthResponseDto?>(null, "RegisterFailed", "RegisterFailed", ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto, [FromQuery] string? lang)
        {
            try
            {
                var user = await _authService.AuthenticateAsync(loginDto.Email, loginDto.Password);

                if (user == null)
                    return BadRequest(new { message = _localizer["InvalidCredentials"] });

                // If lang provided → use it & save in DB, otherwise fallback to user's saved lang
                string finalLang;
                if (!string.IsNullOrWhiteSpace(lang))
                {
                    finalLang = lang;

                    if (user.PreferredLanguage != lang)
                    {
                        user.PreferredLanguage = lang;
                        await _authService.UpdatePreferredLanguageAsync(user.Id, lang);
                    }
                }
                else
                {
                    finalLang = user.PreferredLanguage ?? "en";
                }

                // Apply culture
                var culture = new CultureInfo(finalLang);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;

                var token = _authService.GenerateAccessToken(user);
                var refreshToken = await _authService.GenerateRefreshTokenAsync(user);

                var response = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    UserId = user.Id,
                    Email = user.Email,
                    UserName = $"{user.FirstName} {user.LastName}",
                    Role_Id = user.RoleId,
                    ExpiresAt = _authService.GetTokenExpirationDate(token),
                    PreferredLang = finalLang
                };

                return Ok(new
                {
                    data = response,
                    message = new
                    {
                        name = "LoginSuccess",
                        value = _localizer["LoginSuccess"], // localized text in finalLang
                        resourceNotFound = false,
                        searchedLocation = "BRS.WebFramework.Resources.Resources.SharedResource"
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = _localizer["LoginFailed"], details = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto refreshTokenDto)
        {
            var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);

            if (result == null)
                return LocalizedResponse<AuthResponseDto?>(null, "InvalidOrExpiredRefreshToken", "InvalidOrExpiredRefreshToken");

            return LocalizedResponse(result, "TokenRefreshed", "TokenRefreshFailed");
        }

        [Authorize]
        [HttpPost("revoke")]
        public async Task<IActionResult> RevokeToken(RefreshTokenDto refreshTokenDto)
        {
            var result = await _authService.RevokeRefreshTokenAsync(refreshTokenDto.RefreshToken);

            if (!result)
                return LocalizedResponse<bool>(false, "TokenNotFound", "TokenNotFound");

            return LocalizedResponse<bool>(true, "TokenRevokedSuccess", "TokenRevokedFailed");
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshTokenDto? refreshTokenDto = null)
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var expiry = jwtToken.ValidTo;

            _tokenBlacklistService.BlacklistToken(token, expiry);

            if (refreshTokenDto != null && !string.IsNullOrEmpty(refreshTokenDto.RefreshToken))
            {
                await _authService.RevokeRefreshTokenAsync(refreshTokenDto.RefreshToken);
            }
            return LocalizedResponse<bool>(true, "LogoutSuccess", "LogoutFailed");
        }
    }
}
