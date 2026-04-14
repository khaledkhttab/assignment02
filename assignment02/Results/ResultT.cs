public class Result<T> : Result
{
    public T Data { get; set; }

    public static Result<T> Success(T data)
        => new() { IsSuccess = true, Data = data };

    public static Result<T> Failure(string error)
        => new() { IsSuccess = false, Error = error };
}