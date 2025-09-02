namespace CognitiveLoadMeasurer.Domain.Models
{

    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static OperationResult SuccessResult(string message = null) => new OperationResult { Success = true, Message = message };
        public static OperationResult FailureResult(string message) => new OperationResult { Success = false, Message = message };
    }


    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        public static OperationResult<T> SuccessResult(T data, string message = null) => new OperationResult<T> { Success = true, Message = message, Data = data };
        public static OperationResult<T> FailureResult(string message) => new OperationResult<T> { Success = false, Message = message };
    }

}
