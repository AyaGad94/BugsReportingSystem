
using Microsoft.AspNetCore.Http;
namespace BRS.WebFramework.Requests
{
    public class UserUpdateRequest
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }

        public string? Password { get; set; }

        public IFormFile? ProfilePicture { get; set; }
    }
}
