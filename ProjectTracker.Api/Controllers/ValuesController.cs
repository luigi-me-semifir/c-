using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Application.DTOs;
using ProjectTracker.Application.Interfaces;

namespace ProjectTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjectDto>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _projectService.GetAllProjectsAsync(pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var result = await _projectService.GetProjectAsync(id);
        return Ok(result);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<PagedResult<ProjectDto>>> GetByStatus(string status, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _projectService.GetProjectsByStatusAsync(status, pageNumber, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create([FromBody] CreateProjectDto dto)
    {
        var result = await _projectService.CreateProjectAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectDto>> Update(int id, [FromBody] CreateProjectDto dto)
    {
        var result = await _projectService.UpdateProjectAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _projectService.DeleteProjectAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/anomalies")]
    public async Task<ActionResult<IEnumerable<string>>> GetAnomalies(int id)
    {
        var result = await _projectService.GetProjectAnomaliesAsync(id);
        return Ok(result);
    }
}