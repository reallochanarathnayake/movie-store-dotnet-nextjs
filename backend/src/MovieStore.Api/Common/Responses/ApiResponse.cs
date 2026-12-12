using System.Text.Json.Serialization;

namespace MovieStore.Api.Common.Responses
{
    public sealed record ApiResponse<T>
    {
        public bool Success { get; init; }
        public string Message = string.Empty;
        
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }
        
        public IReadOnlyCollection<ApiError?> Errors { get; init; } = [];

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? Meta { get; init; }

        public static ApiResponse<T> Ok(T data, string message, object? meta = null)
        {
            return new ApiResponse<T>()
            {
                Success = true,
                Message = message,
                Data = data,
                Meta = meta
            };
        }

        public static ApiResponse<T> Fail(string message, IReadOnlyCollection<ApiError> errors)
        {
            return new ApiResponse<T>()
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }
    }
}
