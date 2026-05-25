namespace ProjectTracker.Core.Models;

public class StudyProject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ProjectStatus Status { get; set; } = ProjectStatus.New;
    public string Priority { get; set; } = "Normal";
    public DateTime? Deadline { get; set; }

    public void ChangeStatus(ProjectStatus newStatus)
    {
        Status = newStatus;
    }
}
