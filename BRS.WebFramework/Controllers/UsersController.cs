using BRS.BLL.DTOs.Auth;
using BRS.BLL.DTOs.Users;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Auth;
using BRS.BLL.Services.Users;
using BRS.WebFramework.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BRS.WebFramework.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private readonly IWebHostEnvironment _env;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public UsersController(
            IUserService userService,
            IAuthService authService,
            IWebHostEnvironment env,
            IStringLocalizer<SharedResource> localizer)
        {
            _userService = userService;
            _authService = authService;
            _env = env;
            _localizer = localizer;
        }

        // GET: api/Users
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { message = _localizer["UserNotFound"] });

            return Ok(new { data = user, message = _localizer["UserRetrievedSuccess"] });
        }

        // GET: api/users/my-profile
        [HttpGet("my-profile")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
                return Unauthorized(new { message = _localizer["UserNotAuthenticated"] });

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { message = _localizer["UserNotFound"] });

            return Ok(new { data = user, message = _localizer["UserProfileRetrieved"] });
        }

        // PUT: api/Users/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] UserUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest(new { message = _localizer["UserIdMismatch"] });

            string? profilePicturePath = null;

            if (request.ProfilePicture is not null)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.ProfilePicture.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await request.ProfilePicture.CopyToAsync(stream);

                profilePicturePath = $"/uploads/{fileName}";
            }

            var userUpdateDto = new UserUpdateDto


            //var userUpdateDto = new BLL.DTOs.Users.UserUpdateDto

            {
                Id = request.Id,
                Username = request.Username,
                Email = request.Email,
                ProfilePicturePath = profilePicturePath
            };

            var updated = await _userService.UpdateUserAsync(userUpdateDto);
            if (!updated)
                return NotFound(new { message = _localizer["UserNotFound"] });

            var updatedUser = await _userService.GetUserByIdAsync(id);
            return Ok(new { data = updatedUser, message = _localizer["UserUpdatedSuccess"] });
            //main-fixed
            //var updatedUser = await _userService.GetUserByIdAsync(id);
            //return Ok(updatedUser);
            //return Ok(new { message = "Profile is Updated Successfully" });
        }

        // PUT: api/Users/change-password
        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new { message = _localizer["UserNotAuthenticated"] });

            var result = await _authService.ChangePasswordAsync(int.Parse(userId), changePasswordDto);
            if (!result)
                return BadRequest(new { message = _localizer["PasswordChangeFailed"] });

            return Ok(new { message = _localizer["PasswordChangedSuccess"] });
        }

        // PUT: api/Users/change-role
        [HttpPut("change-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ChangeUserRole(ChangeUserRoleDto changeRoleDto)
        {
            var result = await _userService.ChangeUserRoleAsync(changeRoleDto.UserId, changeRoleDto.RoleId);
            if (!result)
                return NotFound(new { message = _localizer["UserNotFound"] });

            return Ok(new { message = _localizer["UserRoleUpdatedSuccess"] });
        }

        // DELETE: api/Users/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);
            if (!deleted)
                return NotFound(new { message = _localizer["UserNotFound"] });

            return Ok(new { message = _localizer["UserDeletedSuccess"] });
            //return Ok(new { message = $"User with ID {id} has been deleted successfully" });
        }
    }
}
