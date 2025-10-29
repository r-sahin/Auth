namespace Auth.Domain.Results;
public class Result
{
    public bool IsSuccess { get; protected set; }
    public bool IsFailure => !IsSuccess;
    public string Message { get; protected set; } = string.Empty;
    public List<string> Errors { get; protected set; } = new();

    public Result()
    {
        IsSuccess = false;
        Message = string.Empty;
        Errors = new List<string>();
    }
    protected Result(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    protected Result(bool isSuccess, string message, List<string> errors)
    {
        IsSuccess = isSuccess;
        Message = message;
        Errors = errors;
    }

    public static Result Success(string message = "") => new(true, message);
    public static Result Failure(string message) => new(false, message);
    public static Result Failure(string message, List<string> errors) => new(false, message, errors);

    public static Result<T> Success<T>(T data, string message = "") => new(data, true, message);
    public static Result<T> Failure<T>(string message) => new(default!, false, message);
    public static Result<T> Failure<T>(string message, List<string> errors) => new(default!, false, message, errors);
}
public class Result<T> : Result
{
    public T Data { get; private set; }

    public Result(T data, bool isSuccess, string message) : base(isSuccess, message)
    {
        Data = data;
    }

    public Result(T data, bool isSuccess, string message, List<string> errors) : base(isSuccess, message, errors)
    {
        Data = data;
    }
}
