using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRS.BLL.DTOs.Dashboard
{
    public class SearchResultDto
    {
        public List<SearchItemDto> Projects { get; set; } = new();
        public List<SearchItemDto> Tasks { get; set; } = new();
        public List<SearchItemDto> Bugs { get; set; } = new();
    }

    public class SearchItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Status { get; set; }
        public string? ProjectName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
