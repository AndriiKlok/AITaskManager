namespace AITaskManager.Application.DTOs;

public class UpdateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = "Medium";
    public DateTime? Deadline { get; set; }
    public string? AssignedTo { get; set; }
    public string? Category { get; set; }
}
