using BRS.DAL.Models;

public class Story : BaseEntity
{
    //public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int ProjectId { get; set; }
    public int StatusId { get; set; }
    public Project Project { get; set; } = null!;
    public StoryStatus Status { get; set; } = null!;
    public ICollection<Bug> Bugs { get; set; }
    public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();

}
