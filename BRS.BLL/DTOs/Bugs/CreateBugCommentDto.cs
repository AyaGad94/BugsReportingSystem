namespace BRS.BLL.DTOs.Bugs
{
    public class CreateBugCommentDto
    {
        public int BugId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; }
        public int? ParentCommentId { get; set; } 

    }
}
