using BRS.BLL.DTOs.Auth;
using BRS.BLL.DTOs.Users;
using BRS.BLL.Interfaces;
using BRS.BLL.Services.Auth;
using BRS.BLL.Services.Users;
using BRS.WebFramework.Requests;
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
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // POST: api/Users
        // Authorize to admin only
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(UserDto userDto)
        {
            var createdUser = await _userService.CreateUserAsync(userDto);
            return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
        }

        // PUT: api/Users/5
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


            var userDto = new UserDto
            {
                Id = request.Id,
                Username = request.Username,
                Email = request.Email
            };

            var updated = await _userService.UpdateUserAsync(userDto, profilePicturePath);
            if (!updated)
                return NotFound();

            return Ok();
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


        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);
            if (!deleted)
                return NotFound();

            return Ok();
        }
    }
}
