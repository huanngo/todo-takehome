using TodoApi.Models;

namespace TodoApi.Contracts;

public record CreateTodoRequest(
    string Title,
    string? Description,
    DateOnly? DueDate,
    TodoPriority Priority = TodoPriority.Medium);

public record UpdateTodoRequest(
    string Title,
    string? Description,
    DateOnly? DueDate,
    TodoPriority Priority,
    TodoStatus Status);

public record UpdateTodoStatusRequest(TodoStatus Status);

public record TodoResponse(
    Guid Id,
    string Title,
    string? Description,
    DateOnly? DueDate,
    TodoPriority Priority,
    TodoStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? CompletedAt);
