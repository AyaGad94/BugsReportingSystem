using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Your Current Password is Required to Proceed")]
        public string OldPassword { get; set; } =  null!;

        [Required(ErrorMessage = "A NewPassword is Required to Proceed")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Please enter a New Password that is between 8 and 50 characters")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "A ConfirmNewPassword is Required to Proceed")]
        [Compare("NewPassword", ErrorMessage = "The NewPassword and ConfirmNewPassword must be the same")]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}