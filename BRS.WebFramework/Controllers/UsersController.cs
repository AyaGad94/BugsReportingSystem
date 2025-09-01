using BRS.BLL.DTOs.Auth;
using BRS.BLL.DTOs.Users;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Auth;
using BRS.BLL.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using BRS.BLL.Interfaces; //#JA
using Microsoft.AspNetCore.Hosting; //#JA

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

        public UsersController(IUserService userService, IAuthService authService, IWebHostEnvironment env)
        {
            _userService = userService;
            _authService = authService;
            _env = env;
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
                return NotFound();

            return Ok(user);
        }

        // GET: api/users/me
        [HttpGet("my-profile")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int id))
            {
                return Unauthorized();
            }

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // POST: api/Users
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(UserDto userDto)
        {
            var createdUser = await _userService.CreateUserAsync(userDto);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }

        // PUT: api/Users/5
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] UserUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest("User ID mismatch");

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


            var userUpdateDto = new BLL.DTOs.Users.UserUpdateDto
            {
                Id = request.Id,
                Username = request.Username,
                Email = request.Email,

                ProfilePicturePath = profilePicturePath
                
            };

            var updated = await _userService.UpdateUserAsync(userUpdateDto);
            if (!updated)
                return NotFound();

            //var updatedUser = await _userService.GetUserByIdAsync(id);
            //return Ok(updatedUser);
            return Ok(new { message = "Profile is Updated Successfully" });

        }

        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            var token = HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
            //Console.WriteLine($"[CHANGE-PASSWORD] User attempting to change password with token: {token.Substring(0, Math.Min(20, token.Length))}...");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //Console.WriteLine($"[CHANGE-PASSWORD] User ID from token: {userId}");

            if (userId == null)
                return Unauthorized(new { message = "User not authenticated" });

            var result = await _authService.ChangePasswordAsync(int.Parse(userId), changePasswordDto);
            if (!result)
                return BadRequest(new { message = "Request Failed! Please Try again" });
            return Ok(new { message = "Password changed successfully" });
        }

        // PUT: api/Users/change-role
        [HttpPut("change-role")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> ChangeUserRole(ChangeUserRoleDto changeRoleDto)
        {
            var result = await _userService.ChangeUserRoleAsync(changeRoleDto.UserId, changeRoleDto.RoleId);
            if (!result)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(new { message = "User role updated successfully" });
        }

        // DELETE: api/Users/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = $"User with ID {id} has been deleted successfully" });
        }
    }
}
