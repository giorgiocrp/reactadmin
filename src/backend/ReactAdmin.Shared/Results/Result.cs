namespace ReactAdmin.Shared.Results;

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    protected Result(bool isSuccess, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result Success() => new(true, null, 200);

    public static Result Failure(string error, int statusCode = 400) =>
        new(false, error, statusCode);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(T value) : base(true, null, 200) => Value = value;

    private Result(string error, int statusCode) : base(false, error, statusCode) { }

    public static Result<T> Success(T value) => new(value);

    public new static Result<T> Failure(string error, int statusCode = 400) =>
        new(error, statusCode);
}
