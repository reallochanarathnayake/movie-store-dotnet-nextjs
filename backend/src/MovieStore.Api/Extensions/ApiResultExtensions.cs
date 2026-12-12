using ErrorOr;
using MovieStore.Api.Common.Responses;

namespace MovieStore.Api.Extensions
{
    public static class ApiResultExtensions
    {
        public static IResult ToOk<T>(this ErrorOr<T> result, string message) =>
            Results.Ok(ApiResponse<T>.Ok(result.Value, message));

        public static IResult ToCreated<T>(this ErrorOr<T> result, string location, string message) =>
            Results.Created(location, ApiResponse<T>.Ok(result.Value, message));

        public static IResult ToFail(this List<Error> errors)
        {
            var (statusCode, message) = errors[0].Type switch
            {
                ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation failed."),
                ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Authentication is required."),
                ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "You do not have permission to perform this operation."),
                ErrorType.NotFound => (StatusCodes.Status404NotFound, "Resource not found."),
                ErrorType.Conflict => (StatusCodes.Status409Conflict, "A conflict occurred."),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            var apiErrors = errors
                .Select(e => new ApiError
                {
                    Code = e.Code,
                    Message = e.Description,
                    Type = e.Type.ToString()
                }).ToArray();

            return Results.Json(
                ApiResponse<object>.Fail(message, apiErrors),
                statusCode: statusCode);
        }
    }
}
