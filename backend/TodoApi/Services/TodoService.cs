using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TodoApi.Common;
using TodoApi.Contracts;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private const int MaxPageSize = 100;

    private readonly TodoDbContext _db;

    public TodoService(TodoDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<TodoResponse>> GetTodosAsync(TodoQueryParameters query, CancellationToken cancellationToken)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        IQueryable<TodoItem> q = _db.Todos.AsNoTracking().Where(t => !t.IsDeleted);

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            q = q.Where(t => t.Title.Contains(search) || (t.Description != null && t.Description.Contains(search)));
        }

        if (query.Status is { } status)
            q = q.Where(t => t.Status == status);

        if (query.Priority is { } priority)
            q = q.Where(t => t.Priority == priority);

        // sort
        var sortBy = (query.SortBy ?? "").Trim().ToLowerInvariant();
        var desc = query.Desc;
        q = sortBy switch
        {
            "duedate"  => desc ? q.OrderByDescending(t => t.DueDate)   : q.OrderBy(t => t.DueDate),
            "priority" => desc ? q.OrderByDescending(t => t.Priority)  : q.OrderBy(t => t.Priority),
            "status"   => desc ? q.OrderByDescending(t => t.Status)    : q.OrderBy(t => t.Status),
            "title"    => desc ? q.OrderByDescending(t => t.Title)     : q.OrderBy(t => t.Title),
            _          => desc ? q.OrderByDescending(t => t.CreatedAt) : q.OrderBy(t => t.CreatedAt),
        };

        var totalCount = await q.CountAsync(cancellationToken);
        var items = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => ToResponse(t))
            .ToListAsync(cancellationToken);

        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResponse<TodoResponse>(items, page, pageSize, totalCount, totalPages);
    }

    public async Task<TodoResponse?> GetTodoAsync(Guid id, CancellationToken cancellationToken)
    {
        var t = await _db.Todos
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);

        return t is null ? null : ToResponse(t);
    }

    public async Task<ServiceResult<TodoResponse>> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken)
    {
        var errors = Validate(request.Title, request.Description);
        if (errors.Count > 0)
        {
            return ServiceResult<TodoResponse>.Failure("Invalid todo input.", errors);
        }

        var now = DateTimeOffset.UtcNow;
        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = NormalizeDescription(request.Description),
            DueDate = request.DueDate,
            Priority = request.Priority,
            Status = TodoStatus.Active,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _db.Todos.Add(todo);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<TodoResponse>.Success(ToResponse(todo));
    }

    public async Task<ServiceResult<TodoResponse>> UpdateTodoAsync(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        var errors = Validate(request.Title, request.Description);
        if (errors.Count > 0)
        {
            return ServiceResult<TodoResponse>.Failure("Invalid todo input.", errors);
        }

        var todo = await _db.Todos.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (todo is null)
        {
            return ServiceResult<TodoResponse>.Failure("Todo not found.", statusCode: StatusCodes.Status404NotFound);
        }

        todo.ApplyUpdate(request.Title, request.Description, request.DueDate, request.Priority, request.Status);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<TodoResponse>.Success(ToResponse(todo));
    }

    public async Task<ServiceResult<TodoResponse>> UpdateStatusAsync(Guid id, UpdateTodoStatusRequest request, CancellationToken cancellationToken)
    {
        var todo = await _db.Todos.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (todo is null)
        {
            return ServiceResult<TodoResponse>.Failure("Todo not found.", statusCode: StatusCodes.Status404NotFound);
        }

        todo.SetStatus(request.Status);
        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<TodoResponse>.Success(ToResponse(todo));
    }

    public async Task<bool> DeleteTodoAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _db.Todos.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, cancellationToken);
        if (todo is null) return false;

        todo.IsDeleted = true;
        todo.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? NormalizeDescription(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static Dictionary<string, string[]> Validate(string? title, string? description)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors["title"] = new[] { "Title is required." };
        }
        else if (title.Trim().Length > 120)
        {
            errors["title"] = new[] { "Title must be 120 characters or less." };
        }

        if (description is { Length: > 1000 })
        {
            errors["description"] = new[] { "Description must be 1000 characters or less." };
        }

        return errors;
    }

    private static TodoResponse ToResponse(TodoItem t) => new(
        t.Id,
        t.Title,
        t.Description,
        t.DueDate,
        t.Priority,
        t.Status,
        t.CreatedAt,
        t.UpdatedAt,
        t.CompletedAt);
}
