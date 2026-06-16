using FluentValidation;
using MockZStore.BuildingBlocks.Abstractions.Pipelines;

namespace MockZStore.BuildingBlocks.Infrastructure.Pipelines;

public class ValidationPipeline<TRequest, TResult> : IPipeline<TRequest, TResult>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationPipeline(IEnumerable<IValidator<TRequest>> validators = null!)
    {
        _validators = validators ?? Enumerable.Empty<IValidator<TRequest>>();
    }

    public async Task<TResult> HandleAsync(TRequest request, Func<Task<TResult>> next, CancellationToken cancellationToken = default)
    {
        if (_validators != null && _validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var failures = new List<string>();

            foreach (var v in _validators)
            {
                var result = await v.ValidateAsync(context, cancellationToken).ConfigureAwait(false);

                if (!result.IsValid)
                {
                    failures.AddRange(result.Errors.Select(e => e.ErrorMessage));
                }
            }

            if (failures.Any())
            {
                throw new Abstractions.Exceptions.ValidationException(string.Join("; ", failures));
            }
        }

        return await next().ConfigureAwait(false);
    }
}
