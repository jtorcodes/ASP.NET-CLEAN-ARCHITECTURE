using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Server.Application.Interfaces;

namespace Server.Application.Common;

public sealed class RequestDispatcher : IRequestDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public RequestDispatcher(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public async Task<TResponse> Dispatch<TResponse>(IRequest<TResponse> request, CancellationToken token)
    {
        var validationErrors = await ValidateRequestAsync(request, token);
        if (validationErrors.Any())
        {
            if (typeof(TResponse) == typeof(Result))
            {
                return (TResponse)(object)Result.Failure(validationErrors, ResultErrorCode.Validation);
            }

            if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
            {
                var resultType = typeof(Result<>).MakeGenericType(typeof(TResponse).GenericTypeArguments[0]);
                var failureMethod = resultType.GetMethod(
                    "Failure",
                    new[] { typeof(IEnumerable<string>), typeof(ResultErrorCode) });

                if (failureMethod is null)
                {
                    throw new InvalidOperationException("Could not build validation failure result.");
                }

                return (TResponse)failureMethod.Invoke(null, new object[] { validationErrors, ResultErrorCode.Validation })!;
            }

            throw new InvalidOperationException("Unsupported request response type for validation.");
        }

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = _serviceProvider.GetRequiredService(handlerType);
        return await handler.Handle((dynamic)request, token);
    }

    private async Task<List<string>> ValidateRequestAsync<TResponse>(IRequest<TResponse> request, CancellationToken token)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
        var validators = _serviceProvider.GetServices(validatorType);
        var errors = new List<string>();

        foreach (dynamic validator in validators)
        {
            var validationResult = await validator.ValidateAsync((dynamic)request, token);
            if (!validationResult.IsValid)
            {
                foreach (dynamic error in validationResult.Errors)
                {
                    errors.Add((string)error.ErrorMessage);
                }
            }
        }

        return errors;
    }
}
