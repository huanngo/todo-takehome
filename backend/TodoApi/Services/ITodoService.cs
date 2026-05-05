using TodoApi.Common;
using TodoApi.Contracts;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<PagedResponse<TodoResponse>> GetTodosAsync(TodoQueryParameters query, CancellationToken cancellationToken);
    Task<TodoResponse?> GetTodoAsync(Guid id, CancellationToken cancellationToken);
    Task<ServiceResult<TodoResponse>> CreateTodoAsync(CreateTodoRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<TodoResponse>> UpdateTodoAsync(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken);
    Task<ServiceResult<TodoResponse>> UpdateStatusAsync(Guid id, UpdateTodoStatusRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteTodoAsync(Guid id, CancellationToken cancellationToken);
}
