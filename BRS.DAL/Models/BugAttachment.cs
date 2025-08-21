using System.ComponentModel.DataAnnotations.Schema;

namespace BRS.DAL.Models
{
    public class BugAttachment : BaseEntity
    {
        [ForeignKey("Bug")]
        public int BugId { get; set; }
        public Bug Bug { get; set; }  
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public int FileSize { get; set; }
    }
}
