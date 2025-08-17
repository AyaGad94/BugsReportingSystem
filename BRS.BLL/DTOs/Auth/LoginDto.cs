using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "An Email Address is Required to Proceed")]
        [EmailAddress(ErrorMessage = "The email address you entered is not in a valid format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "A Password is Required to Proceed")]
        public string Password { get; set; } = null!;
    }
}
