using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Users
{
    public class UserUpdateDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string ? Email { get; set; }
        public IFormFile ? ProfilePicture { get; set; }
        public string ? ProfilePicturePath { get; set; }
    }
}
