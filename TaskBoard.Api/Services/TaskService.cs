using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskService
{
    Task<(PagedResult<TaskSummaryDto>? Result, string? Error)> GetTasksAsync(
        int projectId, string? status, string? priority,
        string sortBy, string sortDir, int page, int pageSize);
    Task<TaskDetailDto?> GetByIdAsync(int id);
    Task<(TaskSummaryDto? Task, Dictionary<string, string>? Errors)> CreateAsync(int projectId, TaskCreateDto dto);
    Task<(bool Success, Dictionary<string, string>? Errors)> UpdateAsync(int id, TaskUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    public TaskService(AppDbContext db) => _db = db;

    public async Task<(PagedResult<TaskSummaryDto>?, string?)> GetTasksAsync(
        int projectId, string? status, string? priority,
        string sortBy, string sortDir, int page, int pageSize)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == projectId))
            return (null, "not_found");

        var query = _db.Tasks.Where(t => t.ProjectId == projectId).AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<Models.TaskStatus>(status, out var s))
            query = query.Where(t => t.Status == s);
        if (!string.IsNullOrEmpty(priority) && Enum.TryParse<Priority>(priority, out var p))
            query = query.Where(t => t.Priority == p);

        query = (sortBy, sortDir == "asc") switch
        {
            ("dueDate", true)  => query.OrderBy(t => t.DueDate),
            ("dueDate", false) => query.OrderByDescending(t => t.DueDate),
            ("priority", true) => query.OrderBy(t => t.Priority),
            ("priority", false)=> query.OrderByDescending(t => t.Priority),
            (_, true)          => query.OrderBy(t => t.CreatedAt),
            _                  => query.OrderByDescending(t => t.CreatedAt),
        };

        var total = await query.CountAsync();
        pageSize = Math.Min(pageSize, 50);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new TaskSummaryDto(t.Id, t.ProjectId, t.Title, t.Description,
                t.Priority.ToString(), t.Status.ToString(), t.DueDate, t.CreatedAt, t.UpdatedAt))
            .ToListAsync();

        return (new PagedResult<TaskSummaryDto>(items, page, pageSize, total,
            (int)Math.Ceiling((double)total / pageSize)), null);
    }

    public async Task<TaskDetailDto?> GetByIdAsync(int id)
    {
        var t = await _db.Tasks.Include(t => t.Comments).FirstOrDefaultAsync(t => t.Id == id);
        if (t == null) return null;
        return new TaskDetailDto(t.Id, t.ProjectId, t.Title, t.Description,
            t.Priority.ToString(), t.Status.ToString(), t.DueDate, t.CreatedAt, t.UpdatedAt,
            t.Comments.OrderBy(c => c.CreatedAt)
                .Select(c => new CommentDto(c.Id, c.TaskId, c.Author, c.Body, c.CreatedAt)));
    }

    public async Task<(TaskSummaryDto?, Dictionary<string, string>?)> CreateAsync(int projectId, TaskCreateDto dto)
    {
        var errors = Validate(dto.Title, dto.Priority, dto.Status, dto.DueDate, isCreate: true);
        if (errors.Count > 0) return (null, errors);

        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = dto.Title,
            Description = dto.Description,
            Priority = Enum.Parse<Priority>(dto.Priority),
            Status = Enum.Parse<Models.TaskStatus>(dto.Status),
            DueDate = dto.DueDate
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return (new TaskSummaryDto(task.Id, task.ProjectId, task.Title, task.Description,
            task.Priority.ToString(), task.Status.ToString(), task.DueDate, task.CreatedAt, task.UpdatedAt), null);
    }

    public async Task<(bool, Dictionary<string, string>?)> UpdateAsync(int id, TaskUpdateDto dto)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return (false, null);

        var errors = Validate(dto.Title, dto.Priority, dto.Status, dto.DueDate, isCreate: false);
        if (errors.Count > 0) return (false, errors);

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Priority = Enum.Parse<Priority>(dto.Priority);
        task.Status = Enum.Parse<Models.TaskStatus>(dto.Status);
        task.DueDate = dto.DueDate;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return false;
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }

    private static Dictionary<string, string> Validate(
        string title, string priority, string status, DateTime? dueDate, bool isCreate)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(title)) errors["title"] = "Title is required.";
        else if (title.Length > 150) errors["title"] = "Title must be 150 chars or less.";
        if (!Enum.TryParse<Priority>(priority, out _)) errors["priority"] = "Invalid priority.";
        if (!Enum.TryParse<Models.TaskStatus>(status, out _)) errors["status"] = "Invalid status.";
        if (isCreate && dueDate.HasValue && dueDate.Value.Date < DateTime.UtcNow.Date)
            errors["dueDate"] = "Due date must be today or in the future.";
        return errors;
    }
}
