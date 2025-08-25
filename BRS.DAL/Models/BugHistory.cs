using BRS.DAL.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS.DAL.Models
{

    public class BugHistory : BaseEntity
    {
        public int BugId { get; set; }
        public Bug Bug { get; set; }

        public int ChangedBy { get; set; }

        [ForeignKey("ChangedBy")]
        public User User { get; set; }   // Now EF links ChangedBy -> Users(user_id)

        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public string ChangedField { get; set; }
    }
}
