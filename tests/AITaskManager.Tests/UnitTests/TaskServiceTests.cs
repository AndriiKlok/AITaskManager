using AITaskManager.Application.Services;
using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AITaskManager.Core.Interfaces;
using AutoMapper;
using FluentAssertions;
using Moq;

namespace AITaskManager.Tests.UnitTests;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repositoryMock;
    private readonly Mock<IAIService> _aiServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _repositoryMock = new Mock<ITaskRepository>();
        _aiServiceMock = new Mock<IAIService>();
        _mapperMock = new Mock<IMapper>();
        _taskService = new TaskService(_repositoryMock.Object, _aiServiceMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task CreateTaskFromTextAsync_WithValidText_ShouldCreateTask()
    {
        // Arrange
        var inputText = "Call client tomorrow, high priority";
        var aiResult = new AIParseResult
        {
            Title = "Call client",
            Priority = "High",
            Deadline = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd"),
            Confidence = 0.9
        };

        _aiServiceMock.Setup(x => x.ParseTextAsync(inputText))
            .ReturnsAsync(aiResult);

        _repositoryMock.Setup(x => x.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => { t.Id = 1; return t; });

        // Act
        var result = await _taskService.CreateTaskFromTextAsync(inputText);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Title.Should().Be("Call client");
        result.Priority.Should().Be(TaskPriority.High);
        result.RawInput.Should().Be(inputText);
        result.AIConfidence.Should().Be(0.9);
        result.IsCompleted.Should().BeFalse();

        _aiServiceMock.Verify(x => x.ParseTextAsync(inputText), Times.Once);
        _repositoryMock.Verify(x => x.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateTaskFromTextAsync_WithEmptyText_ShouldThrowException()
    {
        // Arrange
        var emptyText = "";

        // Act
        Func<Task> act = async () => await _taskService.CreateTaskFromTextAsync(emptyText);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Task text cannot be empty*");
    }

    [Fact]
    public async Task GetTaskByIdAsync_WhenTaskExists_ShouldReturnTask()
    {
        // Arrange
        var taskId = 1;
        var expectedTask = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            Priority = TaskPriority.Medium
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(expectedTask);

        // Act
        var result = await _taskService.GetTaskByIdAsync(taskId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedTask);
        _repositoryMock.Verify(x => x.GetByIdAsync(taskId), Times.Once);
    }

    [Fact]
    public async Task CompleteTaskAsync_WhenTaskExists_ShouldMarkAsCompleted()
    {
        // Arrange
        var taskId = 1;
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            IsCompleted = false
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(taskId))
            .ReturnsAsync(task);

        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        // Act
        var result = await _taskService.CompleteTaskAsync(taskId);

        // Assert
        result.Should().NotBeNull();
        result.IsCompleted.Should().BeTrue();
        result.CompletedAt.Should().NotBeNull();
        result.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

        _repositoryMock.Verify(x => x.UpdateAsync(It.Is<TaskItem>(t => 
            t.IsCompleted && t.CompletedAt != null)), Times.Once);
    }

    [Fact]
    public async Task GetStatsAsync_ShouldReturnCorrectStatistics()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetTotalCountAsync()).ReturnsAsync(10);
        _repositoryMock.Setup(x => x.GetCompletedCountAsync()).ReturnsAsync(6);
        _repositoryMock.Setup(x => x.GetCountByPriorityAsync())
            .ReturnsAsync(new Dictionary<TaskPriority, int>
            {
                { TaskPriority.High, 3 },
                { TaskPriority.Medium, 5 },
                { TaskPriority.Low, 2 }
            });
        _repositoryMock.Setup(x => x.GetAverageAIConfidenceAsync()).ReturnsAsync(0.85);

        // Act
        var result = await _taskService.GetStatsAsync();

        // Assert
        result.Should().NotBeNull();
        result.TotalTasks.Should().Be(10);
        result.CompletedTasks.Should().Be(6);
        result.PendingTasks.Should().Be(4);
        result.ByPriority.Should().ContainKey("high").WhoseValue.Should().Be(3);
        result.ByPriority.Should().ContainKey("medium").WhoseValue.Should().Be(5);
        result.ByPriority.Should().ContainKey("low").WhoseValue.Should().Be(2);
        result.AverageAIConfidence.Should().Be(0.85);
    }
}
