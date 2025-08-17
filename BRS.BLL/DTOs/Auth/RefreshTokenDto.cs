using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Auth
{
    public class RefreshTokenDto
    {
        [Required(ErrorMessage = "A Valid Refresh Token Must be Provided")]
        public string RefreshToken { get; set; } = null!;
    }
}
