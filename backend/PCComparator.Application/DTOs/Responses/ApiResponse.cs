namespace PCComparator.Application.DTOs.Responses;

public record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public ApiError? Error { get; init; }
    public ApiMeta Meta { get; init; } = new() { Timestamp = DateTime.UtcNow };

    public static ApiResponse<T> SuccessResponse(T data)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Meta = new ApiMeta { Timestamp = DateTime.UtcNow }
        };
    }

    public static ApiResponse<T> ErrorResponse(string code, string message, List<ValidationError>? details = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Error = new ApiError
            {
                Code = code,
                Message = message,
                Details = details
            },
            Meta = new ApiMeta { Timestamp = DateTime.UtcNow }
        };
    }
}

public record ApiError
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public List<ValidationError>? Details { get; init; }
}

public record ApiMeta
{
    public DateTime Timestamp { get; init; }
}

public record ValidationError(string Field, string Message);
