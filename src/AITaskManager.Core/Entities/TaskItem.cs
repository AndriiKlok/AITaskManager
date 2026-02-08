using AITaskManager.Core.Enums;

namespace AITaskManager.Core.Entities;

public class TaskItem
{
    public int Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? Deadline { get; set; }
    public string? AssignedTo { get; set; }
    public string? Category { get; set; }
    
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    public string RawInput { get; set; } = string.Empty;
    public double AIConfidence { get; set; }
}
