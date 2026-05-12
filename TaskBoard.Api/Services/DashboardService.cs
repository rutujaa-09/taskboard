using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync();
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardDto> GetAsync()
    {
        var now = DateTime.UtcNow;
        var soon = now.AddDays(7);
        var projects = await _db.Projects.CountAsync();
        var tasks = await _db.Tasks.ToListAsync();
        return new DashboardDto(
            projects, tasks.Count,
            tasks.Count(t => t.Status == Models.TaskStatus.Todo),
            tasks.Count(t => t.Status == Models.TaskStatus.InProgress),
            tasks.Count(t => t.Status == Models.TaskStatus.Review),
            tasks.Count(t => t.Status == Models.TaskStatus.Done),
            tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value < now && t.Status != Models.TaskStatus.Done),
            tasks.Count(t => t.DueDate.HasValue && t.DueDate.Value >= now && t.DueDate.Value <= soon && t.Status != Models.TaskStatus.Done)
        );
    }
}
