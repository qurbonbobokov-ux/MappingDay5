namespace Domain.Responses;

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = "";
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string msg = "")
        => new() { IsSuccess = true, Data = data, Message = msg };

    public static ApiResponse<T> Fail(string msg)
        => new() { IsSuccess = false, Message = msg };
}