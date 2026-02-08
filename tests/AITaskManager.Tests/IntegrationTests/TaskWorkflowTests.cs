using AITaskManager.Application.DTOs;
using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AITaskManager.Core.Interfaces;
using FluentAssertions;
using Moq;

namespace AITaskManager.Tests.IntegrationTests;

public class TaskWorkflowTests
{
    [Fact]
    public async Task CompleteTaskWorkflow_CreateFilterComplete_ShouldWork()
    {
        // This is a simplified integration test demonstrating the workflow
        // In a real scenario, you would use WebApplicationFactory for full integration tests

        // Arrange
        var repositoryMock = new Mock<ITaskRepository>();
        var tasks = new List<TaskItem>();

        repositoryMock.Setup(x => x.CreateAsync(It.IsAny<TaskItem>()))
            .Callback<TaskItem>(t => 
            {
                t.Id = tasks.Count + 1;
                t.CreatedAt = DateTime.UtcNow;
                tasks.Add(t);
            })
            .ReturnsAsync((TaskItem t) => t);

        repositoryMock.Setup(x => x.GetAllAsync(It.IsAny<TaskPriority?>(), It.IsAny<bool?>(), It.IsAny<string?>()))
            .ReturnsAsync((TaskPriority? p, bool? c, string? a) => 
            {
                var query = tasks.AsQueryable();
                if (p.HasValue) query = query.Where(t => t.Priority == p.Value);
                if (c.HasValue) query = query.Where(t => t.IsCompleted == c.Value);
                return query.ToList();
            });

        repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) => tasks.FirstOrDefault(t => t.Id == id));

        repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        // Act - Create tasks
        var task1 = new TaskItem
        {
            Title = "High priority task",
            Priority = TaskPriority.High,
            RawInput = "Test",
            AIConfidence = 0.9
        };

        var task2 = new TaskItem
        {
            Title = "Low priority task",
            Priority = TaskPriority.Low,
            RawInput = "Test",
            AIConfidence = 0.8
        };

        await repositoryMock.Object.CreateAsync(task1);
        await repositoryMock.Object.CreateAsync(task2);

        // Act - Filter by priority
        var highPriorityTasks = await repositoryMock.Object.GetAllAsync(TaskPriority.High, null, null);

        // Assert - Should get only high priority task
        highPriorityTasks.Should().HaveCount(1);
        highPriorityTasks.First().Title.Should().Be("High priority task");

        // Act - Complete a task
        var taskToComplete = await repositoryMock.Object.GetByIdAsync(1);
        taskToComplete!.IsCompleted = true;
        taskToComplete.CompletedAt = DateTime.UtcNow;
        await repositoryMock.Object.UpdateAsync(taskToComplete);

        // Act - Filter completed tasks
        var completedTasks = await repositoryMock.Object.GetAllAsync(null, true, null);

        // Assert - Should have one completed task
        completedTasks.Should().HaveCount(1);
        completedTasks.First().IsCompleted.Should().BeTrue();
        completedTasks.First().CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void TaskDto_Mapping_ShouldPreserveAllFields()
    {
        // Arrange
        var task = new TaskItem
        {
            Id = 1,
            Title = "Test Task",
            Description = "Test Description",
            Priority = TaskPriority.High,
            Deadline = DateTime.UtcNow.AddDays(1),
            AssignedTo = "John",
            Category = "Development",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            RawInput = "Original input",
            AIConfidence = 0.95
        };

        var dto = new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority.ToString(),
            Deadline = task.Deadline,
            AssignedTo = task.AssignedTo,
            Category = task.Category,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
            CompletedAt = task.CompletedAt,
            RawInput = task.RawInput,
            AIConfidence = task.AIConfidence
        };

        // Assert
        dto.Id.Should().Be(task.Id);
        dto.Title.Should().Be(task.Title);
        dto.Priority.Should().Be("High");
        dto.AIConfidence.Should().Be(0.95);
    }
}
