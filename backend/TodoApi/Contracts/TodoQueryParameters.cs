using TodoApi.Models;

namespace TodoApi.Contracts;

public class TodoQueryParameters
{
    public string? Search { get; init; }
    public TodoStatus? Status { get; init; }
    public TodoPriority? Priority { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string SortBy { get; init; } = "createdAt";
    public bool Desc { get; init; } = true;
}
