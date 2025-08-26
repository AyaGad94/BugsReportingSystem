//namespace BRS.BLL.DTOs.ProjectMember
//{
//    public class ProjectMemberDto
//    {
//        public int Id { get; set; }
//        public int ProjectId { get; set; }
//        public int UserId { get; set; }
//        public string ProjectName { get; set; }
//        public string UserName { get; set; }

//    }
//}
namespace BRS.BLL.DTOs.ProjectMember
{
    public class ProjectMemberDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int UserId { get; set; }
        public string ProjectName { get; set; }
        public string UserName { get; set; }

        // Add these:
        public int? RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
