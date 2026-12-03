namespace ModuShop.BuildingBlocks.Domain.Abstractions;

public class Result
{
    protected Result(bool isSuccess, string? errorCode, string? errorMessage)
    {
        if (isSuccess && errorCode is not null)
            throw new InvalidOperationException("Successful result cannot have an error.");
        if (!isSuccess && errorCode is null)
            throw new InvalidOperationException("Failed result must have an error code.");

        IsSuccess = isSuccess;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }

    public static Result Success() => new(true, null, null);
    public static Result Failure(string code, string message) => new(false, code, message);
    public static Result<T> Success<T>(T value) => Result<T>.Success(value);
    public static Result<T> Failure<T>(string code, string message) => Result<T>.Failure(code, message);
}

public class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value) : base(true, null, null) => _value = value;

    private Result(string code, string message) : base(false, code, message) => _value = default;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access value of a failed result.");

    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failure(string code, string message) => new(code, message);
}
