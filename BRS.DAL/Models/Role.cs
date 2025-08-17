using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Models
{
    public class Role //: BaseEntity
    {
        public int RoleId { get; set; } // PK
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; }// = string.Empty;
        public string Description { get; set; }// = string.Empty;
        public ICollection<User> Users { get; set; } = [];
    }
}
