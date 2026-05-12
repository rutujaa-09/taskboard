using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectSummaryDto>> GetAllAsync();
    Task<ProjectDetailDto?> GetByIdAsync(int id);
    Task<(ProjectSummaryDto? Project, string? Error)> CreateAsync(ProjectCreateDto dto);
    Task<(bool Success, string? Error)> UpdateAsync(int id, ProjectUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class ProjectService : IProjectService
{
    private readonly AppDbContext _db;
    public ProjectService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<ProjectSummaryDto>> GetAllAsync()
    {
        return await _db.Projects
            .Select(p => new ProjectSummaryDto(
                p.Id, p.Name, p.Description, p.CreatedAt,
                p.Tasks.Count(t => t.Status == Models.TaskStatus.Todo),
                p.Tasks.Count(t => t.Status == Models.TaskStatus.InProgress),
                p.Tasks.Count(t => t.Status == Models.TaskStatus.Review),
                p.Tasks.Count(t => t.Status == Models.TaskStatus.Done)))
            .ToListAsync();
    }

    public async Task<ProjectDetailDto?> GetByIdAsync(int id)
    {
        var p = await _db.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id);
        if (p == null) return null;
        return new ProjectDetailDto(p.Id, p.Name, p.Description, p.CreatedAt,
            p.Tasks.Select(t => MapTaskSummary(t)));
    }

    public async Task<(ProjectSummaryDto?, string?)> CreateAsync(ProjectCreateDto dto)
    {
        if (await _db.Projects.AnyAsync(p => p.Name == dto.Name))
            return (null, "duplicate_name");
        var p = new Project { Name = dto.Name, Description = dto.Description };
        _db.Projects.Add(p);
        await _db.SaveChangesAsync();
        return (new ProjectSummaryDto(p.Id, p.Name, p.Description, p.CreatedAt, 0, 0, 0, 0), null);
    }

    public async Task<(bool, string?)> UpdateAsync(int id, ProjectUpdateDto dto)
    {
        var p = await _db.Projects.FindAsync(id);
        if (p == null) return (false, "not_found");
        if (await _db.Projects.AnyAsync(x => x.Name == dto.Name && x.Id != id))
            return (false, "duplicate_name");
        p.Name = dto.Name;
        p.Description = dto.Description;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _db.Projects.FindAsync(id);
        if (p == null) return false;
        _db.Projects.Remove(p);
        await _db.SaveChangesAsync();
        return true;
    }

    private static TaskSummaryDto MapTaskSummary(TaskItem t) =>
        new(t.Id, t.ProjectId, t.Title, t.Description,
            t.Priority.ToString(), t.Status.ToString(),
            t.DueDate, t.CreatedAt, t.UpdatedAt);
}
