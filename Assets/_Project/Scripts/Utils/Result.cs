namespace Utils
{
    public readonly struct Result
    {
        public ResultType Type { get; }
        public string Message { get; }
        
        public bool IsSuccess => Type == ResultType.Ok;
        public bool IsError => Type == ResultType.Error;

        private Result(ResultType type, string message)
        {
            Type = type;
            Message = message;
        }

        public static Result Ok()
        {
            return new Result(ResultType.Ok, string.Empty);
        }

        public static Result Error()
        {
            return new Result(ResultType.Error, "An error occurred.");
        }

        public static Result Error(string message)
        {
            return new Result(ResultType.Error, message);
        }

        public enum ResultType
        {
            Ok,
            Error
        }
    }
}