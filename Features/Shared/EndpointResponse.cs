namespace exam_system.Features.Shared;

public class EndpointResponse
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public IDictionary<string, string[]>? Errors { get; init; }
    public DateTime TimeStamp { get; init; } = DateTime.UtcNow;

    public static EndpointResponse Ok(int statusCode = 200, string msg = "") => new()
    {
        Success = true,
        StatusCode = statusCode,
        Message = msg
    };

    public static EndpointResponse Fail(int statusCode = 400, string msg = "",
        IDictionary<string, string[]>? errors = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = msg,
        Errors = errors
    };
}

public class EndpointResponse<T> : EndpointResponse
{
    public T? Data { get; init; }

    public static EndpointResponse<T> Ok(T data, int statusCode = 200, string msg = "") => new()
    {
        Success = true,
        StatusCode = statusCode,
        Message = msg,
        Data = data
    };

    public new static EndpointResponse<T> Fail(int statusCode = 400, string msg = "",
        IDictionary<string, string[]>? errors = null) => new()
    {
        Success = false,
        StatusCode = statusCode,
        Message = msg,
        Errors = errors
    };
}
