using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;

namespace AITaskManager.Core.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(TaskPriority? priority = null, bool? isCompleted = null, string? assignedTo = null);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
    Task<int> GetTotalCountAsync();
    Task<int> GetCompletedCountAsync();
    Task<Dictionary<TaskPriority, int>> GetCountByPriorityAsync();
    Task<double> GetAverageAIConfidenceAsync();
}
