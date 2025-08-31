namespace BRS.BLL.DTOs.Bugs
{
    public class BugHistoryDto
    {
        public int? Id { get; set; }
        public int BugId { get; set; }
        public int ChangedBy { get; set; }
        public string OldStatus { get; set; }
        public string NewStatus { get; set; }
        public string ChangedField { get; set; }
        public string ChangedByUsername { get; set; }   
    }


}
    