using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Tasks
{
    public class TaskHistoryDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string Action { get; set; } = null!;
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public int? OldUserId { get; set; }
        public string? OldUserName { get; set; }
        public int? NewUserId { get; set; }
        public string? NewUserName { get; set; }
        public int? ActionByUserId { get; set; }
        public string? ActionByUserName { get; set; }
        public DateTime CreatedAt { get; set; }
        //public string? CreatedBy { get; set; }
    }
}
