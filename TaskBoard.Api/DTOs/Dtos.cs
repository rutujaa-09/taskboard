namespace TaskBoard.Api.DTOs;

// Project DTOs
public record ProjectCreateDto(string Name, string? Description);
public record ProjectUpdateDto(string Name, string? Description);

public record ProjectSummaryDto(
    int Id, string Name, string? Description, DateTime CreatedAt,
    int TodoCount, int InProgressCount, int ReviewCount, int DoneCount);

public record ProjectDetailDto(
    int Id, string Name, string? Description, DateTime CreatedAt,
    IEnumerable<TaskSummaryDto> Tasks);

// Task DTOs
public record TaskCreateDto(
    string Title, string? Description,
    string Priority, string Status,
    DateTime? DueDate);

public record TaskUpdateDto(
    string Title, string? Description,
    string Priority, string Status,
    DateTime? DueDate);

public record TaskSummaryDto(
    int Id, int ProjectId, string Title, string? Description,
    string Priority, string Status, DateTime? DueDate,
    DateTime CreatedAt, DateTime UpdatedAt);

public record TaskDetailDto(
    int Id, int ProjectId, string Title, string? Description,
    string Priority, string Status, DateTime? DueDate,
    DateTime CreatedAt, DateTime UpdatedAt,
    IEnumerable<CommentDto> Comments);

// Comment DTOs
public record CommentCreateDto(string Author, string Body);
public record CommentDto(int Id, int TaskId, string Author, string Body, DateTime CreatedAt);

// Paginated response
public record PagedResult<T>(
    IEnumerable<T> Data, int Page, int PageSize, int TotalCount, int TotalPages);

// Dashboard
public record DashboardDto(
    int TotalProjects, int TotalTasks,
    int TodoCount, int InProgressCount, int ReviewCount, int DoneCount,
    int OverdueCount, int DueSoonCount);
