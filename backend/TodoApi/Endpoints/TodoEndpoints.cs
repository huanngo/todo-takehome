using TodoApi.Common;
using TodoApi.Contracts;
using TodoApi.Services;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/health", () => Results.Ok(new { status = "ok", utc = DateTimeOffset.UtcNow }));

        var group = app.MapGroup("/api/todos").WithTags("Todos");

        group.MapGet("/", async (
            [AsParameters] TodoQueryParameters query,
            ITodoService service,
            CancellationToken ct) =>
        {
            var todos = await service.GetTodosAsync(query, ct);
            return Results.Ok(todos);
        });

        group.MapGet("/{id:guid}", async (Guid id, ITodoService service, CancellationToken ct) =>
        {
            var todo = await service.GetTodoAsync(id, ct);
            return todo is null
                ? Results.NotFound(new ErrorResponse("Todo not found."))
                : Results.Ok(todo);
        });

        group.MapPost("/", async (CreateTodoRequest request, ITodoService service, CancellationToken ct) =>
        {
            var result = await service.CreateTodoAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/todos/{result.Value!.Id}", result.Value)
                : result.ToErrorResult();
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateTodoRequest request, ITodoService service, CancellationToken ct) =>
        {
            var result = await service.UpdateTodoAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : result.ToErrorResult();
        });

        group.MapPatch("/{id:guid}/status", async (Guid id, UpdateTodoStatusRequest request, ITodoService service, CancellationToken ct) =>
        {
            var result = await service.UpdateStatusAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : result.ToErrorResult();
        });

        group.MapDelete("/{id:guid}", async (Guid id, ITodoService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteTodoAsync(id, ct);
            return deleted
                ? Results.NoContent()
                : Results.NotFound(new ErrorResponse("Todo not found."));
        });

        return app;
    }

    private static IResult ToErrorResult<T>(this ServiceResult<T> result)
    {
        return result.StatusCode switch
        {
            StatusCodes.Status404NotFound => Results.NotFound(result.Error),
            StatusCodes.Status409Conflict => Results.Conflict(result.Error),
            _ => Results.BadRequest(result.Error),
        };
    }
}
