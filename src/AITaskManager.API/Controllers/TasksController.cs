using AITaskManager.Application.DTOs;
using AITaskManager.Core.Entities;
using AITaskManager.Core.Enums;
using AITaskManager.Core.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AITaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(ITaskService taskService, IMapper mapper) : ControllerBase
{
    private readonly ITaskService _taskService = taskService;
    private readonly IMapper _mapper = mapper;

	[HttpPost("parse")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<TaskDto>> ParseAndCreateTask([FromBody] CreateTaskFromTextRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { error = "Task text cannot be empty" });

            var task = await _taskService.CreateTaskFromTextAsync(request.Text);
            var taskDto = _mapper.Map<TaskDto>(task);

            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, taskDto);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, 
                new { error = "AI service is not available. Please ensure Ollama is running." });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, 
                new { error = "Failed to create task", details = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks(
        [FromQuery] string? priority = null,
        [FromQuery] bool? isCompleted = null,
        [FromQuery] string? assignedTo = null)
    {
        TaskPriority? priorityEnum = null;
        if (!string.IsNullOrWhiteSpace(priority) && Enum.TryParse<TaskPriority>(priority, true, out var parsedPriority))
        {
            priorityEnum = parsedPriority;
        }

        var tasks = await _taskService.GetAllTasksAsync(priorityEnum, isCompleted, assignedTo);
        var tasksDto = _mapper.Map<IEnumerable<TaskDto>>(tasks);

        return Ok(tasksDto);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetTaskById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound(new { error = $"Task with ID {id} not found" });

        var taskDto = _mapper.Map<TaskDto>(task);
        return Ok(taskDto);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var updatedTask = _mapper.Map<TaskItem>(request);
            updatedTask = await _taskService.UpdateTaskAsync(id, updatedTask);

            var taskDto = _mapper.Map<TaskDto>(updatedTask);
            return Ok(taskDto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        if (!result)
            return NotFound(new { error = $"Task with ID {id} not found" });

        return NoContent();
    }

    [HttpPatch("{id}/complete")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> CompleteTask(int id)
    {
        try
        {
            var task = await _taskService.CompleteTaskAsync(id);
            var taskDto = _mapper.Map<TaskDto>(task);
            return Ok(taskDto);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(TaskStatsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskStatsDto>> GetStats()
    {
        var stats = await _taskService.GetStatsAsync();
        return Ok(stats);
    }
}
