namespace Server.Application.Common;

public enum ResultErrorCode
{
    Validation,
    NotFound,
    Conflict,
    BadRequest,
    Unauthorized
}

public class Result
{
    protected Result(bool isSuccess, string? error = null, List<string>? errors = null, ResultErrorCode? errorCode = null)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = errors ?? [];
        ErrorCode = errorCode;
    }

    public bool IsSuccess { get; init; }
    public string? Error { get; init; }
    public List<string> Errors { get; init; }
    public ResultErrorCode? ErrorCode { get; init; }

    public static Result Success() => new(true);

    public static Result Failure(string error, ResultErrorCode errorCode = ResultErrorCode.BadRequest) => new(false, error: error, errorCode: errorCode);

    public static Result Failure(IEnumerable<string> errors, ResultErrorCode errorCode = ResultErrorCode.BadRequest) => new(false, errors: errors.ToList(), errorCode: errorCode);
}

public class Result<T> : Result
{
    private Result(bool isSuccess, T? value = default, string? error = null, List<string>? errors = null, ResultErrorCode? errorCode = null)
        : base(isSuccess, error, errors, errorCode)
    {
        Value = value;
    }

    public T? Value { get; init; }

    public static Result<T> Success(T value) => new(true, value: value);

    public static new Result<T> Failure(string error, ResultErrorCode errorCode = ResultErrorCode.BadRequest) => new(false, error: error, errorCode: errorCode);

    public static new Result<T> Failure(IEnumerable<string> errors, ResultErrorCode errorCode = ResultErrorCode.BadRequest) => new(false, errors: errors.ToList(), errorCode: errorCode);
}
