using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _svc;
    public CommentsController(ICommentService svc) => _svc = svc;

    [HttpGet("api/tasks/{taskId}/comments")]
    public async Task<IActionResult> GetByTask(int taskId)
    {
        var (comments, error) = await _svc.GetByTaskAsync(taskId);
        if (error == "not_found") return NotFound();
        return Ok(comments);
    }

    [HttpPost("api/tasks/{taskId}/comments")]
    public async Task<IActionResult> Create(int taskId, CommentCreateDto dto)
    {
        var (comment, errors) = await _svc.CreateAsync(taskId, dto);
        if (errors != null) return BadRequest(new { errors });
        if (comment == null) return NotFound();
        return StatusCode(201, comment);
    }

    [HttpDelete("api/comments/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _svc.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _svc;
    public DashboardController(IDashboardService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _svc.GetAsync());
}
