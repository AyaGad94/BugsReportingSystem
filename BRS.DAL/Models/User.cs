using BRS.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Models
{
    public class User : BaseEntity
    {
        //public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        //public string Role { get; set; }

        public int RoleId { get; set; } // FK
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        
        [ForeignKey(nameof(RoleId))] //roleId
        public Role Role { get; set; }
        public string? ProfilePicturePath { get; set; }

        // Token versioning for forced logout when role changes
        public int TokenVersion { get; set; } = 1;
        public bool IsDeleted { get; set; }

        // Navigation property for refresh tokens
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public ICollection<BugComment> BugComments { get; set; }


        [Column("user_id")]   // Map Id -> user_id
        public new int Id { get; set; }

        public string PreferredLanguage { get; set; } = "en";
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }
    }
}
