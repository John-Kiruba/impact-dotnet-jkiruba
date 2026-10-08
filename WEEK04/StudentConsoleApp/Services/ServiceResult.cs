namespace StudentConsoleApp.Services;

// Result objects, not exceptions or a bare bool: a duplicate roll number or
// an invalid name is an expected, routine outcome here, not an exceptional
// one, so callers shouldn't need a try/catch to tell success from failure.
// A result object also carries a human-readable reason, which a bool alone
// cannot, while staying cheaper to unit-test than asserting on an
// exception's type and message.
public class ServiceResult
{
    public bool Success { get; }
    public string? Error { get; }

    private ServiceResult(bool success, string? error)
    {
        Success = success;
        Error = error;
    }

    public static ServiceResult Ok() => new(true, null);
    public static ServiceResult Fail(string error) => new(false, error);
}

public class ServiceResult<T>
{
    public bool Success { get; }
    public string? Error { get; }
    public T? Data { get; }

    private ServiceResult(bool success, T? data, string? error)
    {
        Success = success;
        Data = data;
        Error = error;
    }

    public static ServiceResult<T> Ok(T data) => new(true, data, null);
    public static ServiceResult<T> Fail(string error) => new(false, default, error);
}
