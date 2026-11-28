namespace SmartBank.API.DTOs
{
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public int StatusCode { get; set; }
        public string TraceId { get; set; }
        public static ApiResponseDto<T> SuccessResponse(T data, string message, int statusCode, string traceId)
        {
            return new ApiResponseDto<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode,
                TraceId = traceId
            };
        }

        public static ApiResponseDto<T> ErrorResponse(string message, int statusCode, string traceId)
        {
            return new ApiResponseDto<T>
            {
                Success = false,
                Message = message,
                Data = default,
                StatusCode = statusCode,
                TraceId = traceId
            };
        }
    }
}
