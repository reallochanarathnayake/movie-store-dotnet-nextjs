using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MovieStore.Api.Common.Responses;

namespace MovieStore.Api.ExceptionHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // In cases response alredy start sending to the client
            // We cannot safely modify the headers or status code
            // So return false because exception handler did not handle any exception
            if (httpContext.Response.HasStarted)
                return false;

            // If client cancel the request just return a client closed connection error and
            // return true because exception handler handles an exception
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                httpContext.Response.StatusCode = 499;
                return true;
            }

            var (status, code, message, type) = exception switch
            {
                // When users trying to modify data at the same time this exception throwed by the ef core
                // Can be usefull when handling cases such as two or more users are trying to book the last ticket
                // TODO: need to configure a concurrency token
                DbUpdateConcurrencyException => (
                    StatusCodes.Status409Conflict,
                    "Concurrency.Conflict",
                    "The resource was modified by another use. Try again later.",
                    "Conflict"
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Unexpected",
                    "An unexpected error occured.",
                    "Unknown"
                )
            };

            var response = ApiResponse<object>.Fail(
                message,
                [new ApiError { Code = code, Message = message, Type = type }]);

            httpContext.Response.StatusCode = status;

            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
