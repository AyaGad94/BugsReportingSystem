namespace BRS.BLL.DTOs.Bugs
    
{
    public class BugAttachmentDto
    {
        public int Id { get; set; }
        public int BugId { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public int FileSize { get; set; }
    }
}
