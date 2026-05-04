namespace TodoApi.Common;

public record ErrorResponse(string Message, IDictionary<string, string[]>? Errors = null);
