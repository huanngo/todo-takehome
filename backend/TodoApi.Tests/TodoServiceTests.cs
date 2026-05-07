using Microsoft.EntityFrameworkCore;
using TodoApi.Contracts;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodoServiceTests
{
    [Fact]
    public async Task Create_blank_title_fails_validation()
    {
        var svc = NewService();

        var result = await svc.CreateTodoAsync(new CreateTodoRequest("   ", null, null), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.True(result.Error!.Errors!.ContainsKey("title"));
    }

    [Fact]
    public async Task Create_valid_persists_todo()
    {
        var svc = NewService();

        var result = await svc.CreateTodoAsync(
            new CreateTodoRequest("Buy milk", "the oat one", null, TodoPriority.High),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Buy milk", result.Value!.Title);
        Assert.Equal(TodoPriority.High, result.Value.Priority);
        Assert.Equal(TodoStatus.Active, result.Value.Status);
    }

    [Fact]
    public async Task Update_blank_title_fails_validation()
    {
        var svc = NewService();
        var created = await svc.CreateTodoAsync(new CreateTodoRequest("Reply to Sam", null, null), CancellationToken.None);

        var result = await svc.UpdateTodoAsync(
            created.Value!.Id,
            new UpdateTodoRequest("", null, null, TodoPriority.Low, TodoStatus.Active),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task Marking_completed_sets_completed_at()
    {
        var svc = NewService();
        var created = await svc.CreateTodoAsync(new CreateTodoRequest("Renew passport", null, null), CancellationToken.None);

        var updated = await svc.UpdateStatusAsync(
            created.Value!.Id,
            new UpdateTodoStatusRequest(TodoStatus.Completed),
            CancellationToken.None);

        Assert.True(updated.IsSuccess);
        var todo = updated.Value!;
        Assert.Equal(TodoStatus.Completed, todo.Status);
        Assert.NotNull(todo.CompletedAt);
    }

    [Fact]
    public async Task Reopening_clears_completed_at()
    {
        var svc = NewService();
        var created = await svc.CreateTodoAsync(new CreateTodoRequest("Pay rent", null, null), CancellationToken.None);
        await svc.UpdateStatusAsync(created.Value!.Id, new UpdateTodoStatusRequest(TodoStatus.Completed), CancellationToken.None);

        var reopened = await svc.UpdateStatusAsync(
            created.Value!.Id,
            new UpdateTodoStatusRequest(TodoStatus.Active),
            CancellationToken.None);

        Assert.True(reopened.IsSuccess);
        Assert.Null(reopened.Value!.CompletedAt);
    }

    [Fact]
    public async Task Delete_missing_returns_false()
    {
        var svc = NewService();

        var deleted = await svc.DeleteTodoAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(deleted);
    }

    [Fact]
    public async Task List_filters_by_status()
    {
        var svc = NewService();
        var a = await svc.CreateTodoAsync(new CreateTodoRequest("Walk dog", null, null), CancellationToken.None);
        await svc.CreateTodoAsync(new CreateTodoRequest("Book dentist", null, null), CancellationToken.None);
        await svc.UpdateStatusAsync(a.Value!.Id, new UpdateTodoStatusRequest(TodoStatus.Completed), CancellationToken.None);

        var page = await svc.GetTodosAsync(
            new TodoQueryParameters { Status = TodoStatus.Completed },
            CancellationToken.None);

        Assert.Single(page.Items);
        Assert.Equal("Walk dog", page.Items[0].Title);
    }

    private static TodoService NewService()
    {
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TodoService(new TodoDbContext(options));
    }
}
