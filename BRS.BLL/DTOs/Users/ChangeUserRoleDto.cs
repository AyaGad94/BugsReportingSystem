using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Users
{
    public class ChangeUserRoleDto
    {
        [Required(ErrorMessage = "User Id is required!")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role Id is required!")]
        public int RoleId { get; set; }
    }
}
