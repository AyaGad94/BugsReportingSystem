using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Auth
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "A First name is Required to Proceed")]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Please enter a first name that is between 2 and 25 characters")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "A Last name is Required to Proceed")]
        [StringLength(25, MinimumLength = 2, ErrorMessage = "Please enter a last name that is between 2 and 25 characters")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "An Email Address is Required to Proceed")]
        [EmailAddress(ErrorMessage = "The email address you entered is not in a valid format")]
        [StringLength(100, ErrorMessage = "Email cannot be longer than 100 characters")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "A Password is Required to Proceed")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Please enter a Password that is between 8 and 50 characters")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "A Confirm Password is Required to Proceed")]
        [Compare("Password", ErrorMessage = "The password and confirmation password must be the same")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
