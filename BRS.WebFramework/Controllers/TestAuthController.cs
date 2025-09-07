using BRS.BLL.Interfaces;
using BRS.BLL.Services;
using BRS.DAL.Models;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TestAuthController(IUserService userService, IAuthService authService, IStringLocalizer<SharedResource> localizer) : ControllerBase
    {
        private readonly IUserService _userService = userService;
        private readonly IAuthService _authService = authService;
        private readonly IStringLocalizer<SharedResource> _localizer = localizer;

        private int GetAuthenticatedUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                throw new UnauthorizedAccessException(_localizer["UserNotAuthenticated"]);
            }
            return userId;
        }

        [HttpGet("test-endpoint")]
        public IActionResult Test()
        {
            try
            {
                int userId = GetAuthenticatedUserId();
                return Ok(new { message = _localizer["TestEndpointWorking"] });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { message = _localizer["Unauthorized"] });
            }
        }

        [HttpGet("check-token-expiry")]
        public IActionResult CheckTokenExpiry()
        {
            try
            {
                var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
                var isExpired = _authService.IsTokenExpired(token);
                var expiryDate = _authService.GetTokenExpirationDate(token);

                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                return Ok(new
                {
                    message = isExpired ? _localizer["TokenExpired"] : _localizer["TokenValid"],
                    isExpired,
                    expiryDate,
                    currentTime = DateTime.UtcNow,
                    timeUntilExpiry = expiryDate - DateTime.UtcNow,
                    tokenDetails = new
                    {
                        issuedAt = jwtToken.IssuedAt,
                        validFrom = jwtToken.ValidFrom,
                        validTo = jwtToken.ValidTo,
                        issuer = jwtToken.Issuer,
                        audience = jwtToken.Audiences
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = _localizer["TokenCheckError"], error = ex.Message });
            }
        }

        [HttpGet("current-tokens")]
        public async Task<IActionResult> GetCurrentTokens()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (userId == 0)
                    return Unauthorized(new { message = _localizer["InvalidUser"] });

                var activeTokens = await _authService.GetActiveRefreshTokensForUserAsync(userId);

                return Ok(new
                {
                    message = _localizer["ActiveTokensRetrieved"],
                    userId,
                    activeTokens,
                    currentTime = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = _localizer["ActiveTokensError"], error = ex.Message });
            }
        }

        [HttpGet("check-refresh-token")]
        public async Task<IActionResult> CheckRefreshToken([FromQuery] string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest(new { message = _localizer["RefreshTokenRequired"] });

            var isExpired = await _authService.IsRefreshTokenExpiredAsync(refreshToken);
            var tokenDetails = await _authService.GetRefreshTokenDetailsAsync(refreshToken);

            return Ok(new
            {
                message = isExpired ? _localizer["RefreshTokenExpired"] : _localizer["RefreshTokenValid"],
                isExpired,
                tokenDetails,
                currentTime = DateTime.UtcNow
            });
        }
    }
}
