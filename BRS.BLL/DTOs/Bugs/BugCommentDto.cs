using System.Text.Json.Serialization;

namespace BRS.BLL.DTOs.Bugs
{
    public class BugCommentDto
    {
        public int Id { get; set; }
        public int BugId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ParentCommentId { get; set; }
        // Make it nullable and ignore if null or empty in JSON
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<BugCommentDto>? Replies { get; set; }
        public int Upvotes { get; set; }
        public int Downvotes { get; set; }





    }
}