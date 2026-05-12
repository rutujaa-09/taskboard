using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _svc;
    public TasksController(ITaskService svc) => _svc = svc;

    [HttpGet("api/projects/{projectId}/tasks")]
    public async Task<IActionResult> GetTasks(
        int projectId,
        [FromQuery] string? status, [FromQuery] string? priority,
        [FromQuery] string sortBy = "createdAt", [FromQuery] string sortDir = "desc",
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (result, error) = await _svc.GetTasksAsync(projectId, status, priority, sortBy, sortDir, page, pageSize);
        if (error == "not_found") return NotFound();
        return Ok(result);
    }

    [HttpPost("api/projects/{projectId}/tasks")]
    public async Task<IActionResult> Create(int projectId, TaskCreateDto dto)
    {
        var (task, errors) = await _svc.CreateAsync(projectId, dto);
        if (errors != null) return BadRequest(new { errors });
        if (task == null) return NotFound();
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpGet("api/tasks/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var t = await _svc.GetByIdAsync(id);
        return t == null ? NotFound() : Ok(t);
    }

    [HttpPut("api/tasks/{id}")]
    public async Task<IActionResult> Update(int id, TaskUpdateDto dto)
    {
        var (success, errors) = await _svc.UpdateAsync(id, dto);
        if (errors != null) return BadRequest(new { errors });
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("api/tasks/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _svc.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
