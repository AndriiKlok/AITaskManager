using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AITaskManager.Core.Interfaces;
using AutoMapper;

namespace AITaskManager.Application.Services;

public class TaskService(ITaskRepository repository, IAIService aiService, IMapper mapper) : ITaskService
{
    private readonly ITaskRepository _repository = repository;
    private readonly IAIService _aiService = aiService;
    private readonly IMapper _mapper = mapper;

	public async Task<TaskItem> CreateTaskFromTextAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Task text cannot be empty", nameof(text));

        var aiResult = await _aiService.ParseTextAsync(text);

        var task = new TaskItem
        {
            Title = aiResult.Title,
            Description = aiResult.Description,
            Priority = ParsePriority(aiResult.Priority),
            Deadline = ParseDeadline(aiResult.Deadline),
            AssignedTo = aiResult.AssignedTo,
            Category = aiResult.Category,
            RawInput = text,
            AIConfidence = aiResult.Confidence,
            IsCompleted = false
        };

        return await _repository.CreateAsync(task);
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync(TaskPriority? priority = null, bool? isCompleted = null, string? assignedTo = null)
    {
        return await _repository.GetAllAsync(priority, isCompleted, assignedTo);
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<TaskItem> UpdateTaskAsync(int id, TaskItem task)
    {
        var existing = await _repository.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Task with ID {id} not found");
		existing.Title = task.Title;
        existing.Description = task.Description;
        existing.Priority = task.Priority;
        existing.Deadline = task.Deadline;
        existing.AssignedTo = task.AssignedTo;
        existing.Category = task.Category;

        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<TaskItem> CompleteTaskAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Task with ID {id} not found");
		task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;

        return await _repository.UpdateAsync(task);
    }

    public async Task<TaskStatsDto> GetStatsAsync()
    {
        var total = await _repository.GetTotalCountAsync();
        var completed = await _repository.GetCompletedCountAsync();
        var byPriority = await _repository.GetCountByPriorityAsync();
        var avgConfidence = await _repository.GetAverageAIConfidenceAsync();

        return new TaskStatsDto
        {
            TotalTasks = total,
            CompletedTasks = completed,
            PendingTasks = total - completed,
            ByPriority = byPriority.ToDictionary(
                kvp => kvp.Key.ToString().ToLower(),
                kvp => kvp.Value
            ),
            AverageAIConfidence = Math.Round(avgConfidence, 2)
        };
    }

    private static TaskPriority ParsePriority(string priority)
    {
        return priority?.ToLowerInvariant() switch
        {
            "high" => TaskPriority.High,
            "low" => TaskPriority.Low,
            _ => TaskPriority.Medium
        };
    }

    private static DateTime? ParseDeadline(string? deadline)
    {
        if (string.IsNullOrWhiteSpace(deadline))
            return null;

        if (DateTime.TryParse(deadline, out var result))
            return result;

        return null;
    }
}
