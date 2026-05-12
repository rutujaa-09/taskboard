using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ICommentService
{
    Task<(IEnumerable<CommentDto>? Comments, string? Error)> GetByTaskAsync(int taskId);
    Task<(CommentDto? Comment, Dictionary<string, string>? Errors)> CreateAsync(int taskId, CommentCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public class CommentService : ICommentService
{
    private readonly AppDbContext _db;
    public CommentService(AppDbContext db) => _db = db;

    public async Task<(IEnumerable<CommentDto>?, string?)> GetByTaskAsync(int taskId)
    {
        if (!await _db.Tasks.AnyAsync(t => t.Id == taskId)) return (null, "not_found");
        var comments = await _db.Comments.Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentDto(c.Id, c.TaskId, c.Author, c.Body, c.CreatedAt))
            .ToListAsync();
        return (comments, null);
    }

    public async Task<(CommentDto?, Dictionary<string, string>?)> CreateAsync(int taskId, CommentCreateDto dto)
    {
        var errors = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(dto.Author)) errors["author"] = "Author is required.";
        if (string.IsNullOrWhiteSpace(dto.Body)) errors["body"] = "Body is required.";
        if (errors.Count > 0) return (null, errors);

        if (!await _db.Tasks.AnyAsync(t => t.Id == taskId)) return (null, null);

        var comment = new Comment { TaskId = taskId, Author = dto.Author, Body = dto.Body };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        return (new CommentDto(comment.Id, comment.TaskId, comment.Author, comment.Body, comment.CreatedAt), null);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var c = await _db.Comments.FindAsync(id);
        if (c == null) return false;
        _db.Comments.Remove(c);
        await _db.SaveChangesAsync();
        return true;
    }
}
