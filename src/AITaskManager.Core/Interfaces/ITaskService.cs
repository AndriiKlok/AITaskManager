using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;

namespace AITaskManager.Core.Interfaces;

public interface ITaskService
{
    Task<TaskItem> CreateTaskFromTextAsync(string text);
    Task<IEnumerable<TaskItem>> GetAllTasksAsync(TaskPriority? priority = null, bool? isCompleted = null, string? assignedTo = null);
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> UpdateTaskAsync(int id, TaskItem task);
    Task<bool> DeleteTaskAsync(int id);
    Task<TaskItem> CompleteTaskAsync(int id);
    Task<TaskStatsDto> GetStatsAsync();
}

public class TaskStatsDto
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public Dictionary<string, int> ByPriority { get; set; } = [];
    public double AverageAIConfidence { get; set; }
}
