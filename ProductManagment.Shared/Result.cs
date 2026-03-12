namespace ProductManagment.API.Shared;

public class Result
{
    public bool IsSuccess { get; protected set; }
    public bool IsError => !IsSuccess;
    public string ErrorMessage { get; protected set; } = string.Empty;
    protected Result(bool isSuccess, string errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static Result Success() => new Result(true,string.Empty);
    public static Result<T> Success<T>(T value) => new Result<T>(value, true, string.Empty);
    public static Result Failure(string errorMessage) => new Result(false,errorMessage);
    public static Result<T> Failure<T>(string errorMessage) => new Result<T>(false, errorMessage);
}

public class Result<T> : Result
{
    private T _value;
    public T Value => _value;
    protected internal Result(T value, bool isSucess, string errorMessage) : base(isSucess, errorMessage)
    {
        _value = value;
    }

    protected internal Result(bool isSucess, string errorMessage) : base(isSucess, errorMessage)
    {

    }
}