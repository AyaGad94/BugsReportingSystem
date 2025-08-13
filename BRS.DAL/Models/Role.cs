using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Models
{
    public class Role : BaseEntity
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();

    }



}
