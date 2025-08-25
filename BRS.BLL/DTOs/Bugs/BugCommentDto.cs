namespace BRS.BLL.DTOs.Bugs
{
    public class BugCommentDto
    {
        public int Id { get; set; }
        public int BugId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; }
    }
}