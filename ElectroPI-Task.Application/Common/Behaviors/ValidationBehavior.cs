using FluentValidation;
using MediatR;
using Microsoft.IdentityModel.Tokens.Experimental;
using TaskFlow.Application.Common.Errors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var failures = (await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        ))
        .SelectMany(r => r.Errors)
        .Where(f => f != null)
        .ToList();

        if (failures.Any())
        {
            var errors = failures
                .Select(x => new ValidationErrorBody
                {
                    PropertyName = x.PropertyName,
                    ErrorDescription = x.ErrorMessage
                })
                .ToList();

            throw new ValidationExceptionBody(errors);
        }

        return await next();
    }
}