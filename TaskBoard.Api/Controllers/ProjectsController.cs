using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _svc;
    public ProjectsController(IProjectService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _svc.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _svc.GetByIdAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjectCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { errors = new { name = "Name is required." } });
        if (dto.Name.Length > 100)
            return BadRequest(new { errors = new { name = "Name must be 100 chars or less." } });

        var (project, error) = await _svc.CreateAsync(dto);
        if (error == "duplicate_name")
            return Conflict(new { errors = new { name = "A project with this name already exists." } });
        return CreatedAtAction(nameof(GetById), new { id = project!.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProjectUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest(new { errors = new { name = "Name is required." } });

        var (success, error) = await _svc.UpdateAsync(id, dto);
        if (error == "not_found") return NotFound();
        if (error == "duplicate_name")
            return Conflict(new { errors = new { name = "A project with this name already exists." } });
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _svc.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
