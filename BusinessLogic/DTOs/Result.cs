namespace BusinessLogic.DTOs;

public class Result<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> ValidationErrors { get; set; } = new();

    public static Result<T> SuccessResult(T data) => new() { Success = true, Data = data };
    public static Result<T> FailureResult(string error) => new() { Success = false, ErrorMessage = error };

    public static Result<T> ValidationFailure(List<string> errors) =>
        new() { Success = false, ValidationErrors = errors };
}

public class Result
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> ValidationErrors { get; set; } = new();

    public static Result SuccessResult() => new() { Success = true };
    public static Result FailureResult(string error) => new() { Success = false, ErrorMessage = error };
    public static Result ValidationFailure(List<string> errors) => new() { Success = false, ValidationErrors = errors };
}