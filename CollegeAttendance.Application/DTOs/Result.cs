namespace CollegeAttendance.Application.DTOs;

public class Result<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static Result<T> Ok(T data)
    {
        return new Result<T> { Success = true, StatusCode = 200, Data = data };
    }

    public static Result<T> Created(T data)
    {
        return new Result<T> { Success = true, StatusCode = 201, Data = data };
    }

    public static Result<T> NoContent()
    {
        return new Result<T> { Success = true, StatusCode = 204 };
    }

    public static Result<T> Fail(int statusCode, string message)
    {
        return new Result<T> { Success = false, StatusCode = statusCode, Message = message };
    }
}