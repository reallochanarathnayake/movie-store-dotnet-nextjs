using ErrorOr;
using FluentValidation;
using Mediator;

namespace MovieStore.Application.Common.Behaviors
{
    public sealed class ValidationBehavior<TMessage, TResponse>(
        IEnumerable<IValidator<TMessage>> validators)
        : IPipelineBehavior<TMessage, TResponse>
        where TMessage : IMessage
        where TResponse : IErrorOr
    {
        public async ValueTask<TResponse> Handle(
            TMessage message,
            MessageHandlerDelegate<TMessage, TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!validators.Any())
                return await next(message, cancellationToken);

            var context = new ValidationContext<TMessage>(message);

            var results = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = results
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            if (failures.Count == 0)
                return await next(message, cancellationToken);

            var errors = failures
                .Select(f => Error.Validation(code: f.PropertyName, description: f.ErrorMessage))
                .ToList();

            return (TResponse)(dynamic)errors;
        }
    }
}
