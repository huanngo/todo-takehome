using Microsoft.AspNetCore.Http;
using TodoApi.Common;

namespace TodoApi.Services;

public record ServiceResult<T>(T? Value, ErrorResponse? Error, int StatusCode = StatusCodes.Status200OK)
{
    public bool IsSuccess => Error is null;

    public static ServiceResult<T> Success(T value) => new(value, null);

    public static ServiceResult<T> Failure(
        string message,
        IDictionary<string, string[]>? errors = null,
        int statusCode = StatusCodes.Status400BadRequest)
    {
        return new ServiceResult<T>(default, new ErrorResponse(message, errors), statusCode);
    }
}
