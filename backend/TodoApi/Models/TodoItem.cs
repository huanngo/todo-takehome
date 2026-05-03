namespace TodoApi.Models;

public class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateOnly? DueDate { get; set; }
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;
    public TodoStatus Status { get; set; } = TodoStatus.Active;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public void ApplyUpdate(string title, string? description, DateOnly? dueDate, TodoPriority priority, TodoStatus status)
    {
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        DueDate = dueDate;
        Priority = priority;
        SetStatus(status);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        CompletedAt = status == TodoStatus.Completed
            ? CompletedAt ?? DateTimeOffset.UtcNow
            : null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
