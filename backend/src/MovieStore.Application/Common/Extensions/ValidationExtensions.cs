using ErrorOr;
using FluentValidation;

namespace MovieStore.Application.Common.Extensions
{
    public static class ValidationExtensions
    {
        public static async Task<ErrorOr<Success>> ValidateRequestAsync<T>(
            this IValidator<T> validator,
            T request,
            CancellationToken cancellationToken)
        {
            var result = await validator.ValidateAsync(
                request,
                cancellationToken);

            if (result.IsValid) return Result.Success;

            var errors = result.Errors
                .Select(e => Error.Validation(
                    code: e.PropertyName,
                    description: e.ErrorMessage))
                .ToList();

            return errors;
        }
    }
}
