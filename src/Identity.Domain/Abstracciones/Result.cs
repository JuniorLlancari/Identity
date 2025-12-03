namespace Identity.Domain.Abstracciones
{
    public class Result
    {
        public Result(bool isSuccess, string errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
        }

        public static Result Success() => new(true, "Proceso exitiso!");
        public static Result<TValue> Success<TValue>(TValue value)
         => new(value, true, "");
        public static Result Error(string error) => new(false, error);
        public static Result<TValue> Error<TValue>(TValue value , string error) => new(value, false, error);


        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class Result<T> : Result
    {
        public T? Data { get; set; }
        protected internal Result(T? value, bool isSuccess, string errorMessage)
        : base(isSuccess, errorMessage)
        {
            Data = value;
        }
    }


}
