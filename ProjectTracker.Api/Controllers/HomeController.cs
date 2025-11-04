using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Application.DTOs;
using ProjectTracker.Application.Interfaces;

namespace ProjectTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var result = await _taskService.GetTaskAsync(id);
        return Ok(result);
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetByProject(int projectId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _taskService.GetTasksByProjectAsync(projectId, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetByStatus(string status, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _taskService.GetTasksByStatusAsync(status, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("assignee/{assignee}")]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetByAssignee(string assignee, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _taskService.GetTasksByAssigneeAsync(assignee, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskDto dto)
    {
        var result = await _taskService.CreateTaskAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _taskService.DeleteTaskAsync(id);
        return NoContent();
    }
}