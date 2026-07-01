

namespace WebApi.Models
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<ApiError>? Errors { get; set; }
        public object? Meta { get; set; }
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // إدارة الاستجابات الناجحة
        public static ApiResponse<T> Ok(T data, string message = "Request successful", object? meta = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Meta = meta,
                StatusCode = 200
            };
        }

        // Created
        public static ApiResponse<T> Created(T data, string message = "Resource created")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 201
            };
        }

        // Fail
        public static ApiResponse<T> Fail(string message, int statusCode = 400, List<ApiError>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Errors = errors ?? new List<ApiError>
                {
                    new ApiError { Message = message }
                }
            };
        }

        // Validation
        public static ApiResponse<T> Validation(List<ApiError> errors)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = "Validation failed",
                StatusCode = 400,
                Errors = errors
            };
        }

        // Not Found
        public static ApiResponse<T> NotFound(string message = "Resource not found")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 404,
                Errors = new List<ApiError>
                {
                    new ApiError { Message = message, Code = "NOT_FOUND" }
                }
            };
        }

        // Unauthorized
        public static ApiResponse<T> Unauthorized(string message = "Unauthorized")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 401
            };
        }

        // Server Error
        public static ApiResponse<T> ServerError(string message = "Internal server error")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = 500
            };
        }
    }
}
