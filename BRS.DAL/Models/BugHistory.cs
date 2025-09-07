using BRS.DAL.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BRS.DAL.Models
{
    public class BugHistory : BaseEntity
    {
        public int BugId { get; set; }
        public int? ChangedBy { get; set; }
        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public string ChangedField { get; set; }
        //public int? CreatedBy { get; set; }
        //public int? UpdatedBy { get; set; }
        // Navigation properties
        public virtual User? ChangedByUser { get; set; }
        public virtual User? CreatedByUser { get; set; } 
        public virtual Bug? Bug { get; set; }
    }
}
