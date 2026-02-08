using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AITaskManager.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITaskManager.Infrastructure.Data;

public class TaskRepository(AppDbContext context) : ITaskRepository
{
    private readonly AppDbContext _context = context;

	public async Task<IEnumerable<TaskItem>> GetAllAsync(TaskPriority? priority = null, bool? isCompleted = null, string? assignedTo = null)
    {
        var query = _context.Tasks.AsQueryable();

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (isCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == isCompleted.Value);

        if (!string.IsNullOrWhiteSpace(assignedTo))
            query = query.Where(t => t.AssignedTo != null && t.AssignedTo.Contains(assignedTo));

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        task.CreatedAt = DateTime.UtcNow;
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await GetByIdAsync(id);
        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _context.Tasks.CountAsync();
    }

    public async Task<int> GetCompletedCountAsync()
    {
        return await _context.Tasks.CountAsync(t => t.IsCompleted);
    }

    public async Task<Dictionary<TaskPriority, int>> GetCountByPriorityAsync()
    {
        return await _context.Tasks
            .GroupBy(t => t.Priority)
            .Select(g => new { Priority = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Priority, x => x.Count);
    }

    public async Task<double> GetAverageAIConfidenceAsync()
    {
        var tasks = await _context.Tasks.ToListAsync();
		return tasks.Count != 0 ? tasks.Average(t => t.AIConfidence) : 0;
    }
}
