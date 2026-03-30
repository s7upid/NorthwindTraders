namespace NorthwindTraders.Data.Results;

public readonly record struct Result<T>
{
    public bool IsSuccess { get; init; }
    public T? Value { get; init; }
    public string? Error { get; init; }
    public string? Code { get; init; }

    public static Result<T> Ok(T value) =>
        new() { IsSuccess = true, Value = value };

    public static Result<T> Fail(string error, string? code = null) =>
        new() { IsSuccess = false, Error = error, Code = code };

    public static implicit operator Result<T>(T value) => Ok(value);
}
