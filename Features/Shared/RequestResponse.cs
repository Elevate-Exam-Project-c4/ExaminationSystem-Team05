namespace exam_system.Features.Shared;

public class RequestResponse
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public IDictionary<string, string[]>? Errors { get; init; }

    public static RequestResponse Ok(int statusCode = 200) => new()
        { StatusCode = statusCode, Success = true };

    public static RequestResponse Fail(int statusCode = 400,
        IDictionary<string, string[]>? errors = null) => new() {StatusCode = statusCode , Errors = errors };

}
public class RequestResponse<T> : RequestResponse
{
    public T? Data {  get; init; }

    public static RequestResponse<T> Ok(T data, int statusCode = 200)
        => new() { Data = data, StatusCode = statusCode, Success = true };

    public new static RequestResponse<T> Fail(int statusCode = 400,
        IDictionary<string, string[]>? errors = null) => new() { StatusCode = statusCode, Errors = errors };
}
