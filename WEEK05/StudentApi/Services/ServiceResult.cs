namespace StudentApi.Services;

// Result objects, not exceptions: a duplicate roll number or a missing id
// is a routine outcome the controller needs to turn into a specific
// status code (400/404), not something that should unwind the stack.
// IsNotFound lets the controller pick 404 vs 400 from a typed flag rather
// than by inspecting the error message text.
public class ServiceResult
{
    public bool Success { get; }
    public bool IsNotFound { get; }
    public string? Error { get; }

    private ServiceResult(bool success, string? error, bool isNotFound = false)
    {
        Success = success;
        Error = error;
        IsNotFound = isNotFound;
    }

    public static ServiceResult Ok() => new(true, null);
    public static ServiceResult Fail(string error) => new(false, error);
    public static ServiceResult NotFound(string error) => new(false, error, isNotFound: true);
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
