using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.DAL.Models
{
    public class TaskHistory : BaseEntity
    {
        public int TaskId { get; set; }
        public TaskEntity Task { get; set; }

        public string Action { get; set; } = null!; // "ASSIGN", "UNASSIGN", "STATUS_CHANGE", "PRIORITY_CHANGE", "TITLE_CHANGE", "DESCRIPTION_CHANGE"

        public string? FieldName { get; set; } // The Changed Field ("Status", "Priority", "Title", "Description", "AssignedUser")

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        ///public int? OldValueId { get; set; }
        //public int? NewValueId { get; set; }

        public int? OldUserId { get; set; } // For assignment changes
        public User? OldUser { get; set; }

        public int? NewUserId { get; set; } // For assignment changes
        public User? NewUser { get; set; }

        public int? ActionByUserId { get; set; } // Who performed the action
        public User? ActionByUser { get; set; } 
    }
}
