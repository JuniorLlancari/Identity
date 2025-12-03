namespace Identity.WebUi.Models;

public class Result
{
    public bool IsSuccess { get; set; } 
    public string? ErrorMessage { get; set; }
    public string? TipoError { get; set; }
}

public class Result<T> : Result
{
    public T? Data { get; set; }
}

 