using System.Reflection;
using exam_system.Features.Shared;
using FluentValidation;
using MediatR;

namespace exam_system.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : RequestResponse
{
    // built once per TResponse (RequestResponse or RequestResponse<T>)
    private static readonly Func<IDictionary<string, string[]>, TResponse> FailFactory = BuildFailFactory();

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));

        var errors = results
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        return errors.Count != 0 ? FailFactory(errors) : await next();
    }

    private static Func<IDictionary<string, string[]>, TResponse> BuildFailFactory()
    {
        if (typeof(TResponse) == typeof(RequestResponse))
            return errors => (TResponse)RequestResponse.Fail(400, errors);

        // RequestResponse<T>.Fail(int, IDictionary) hides the base one, so look it up on the type itself
        var failMethod = typeof(TResponse).GetMethod(
                             nameof(RequestResponse.Fail),
                             BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly,
                             binder: null,
                             types: [typeof(int), typeof(IDictionary<string, string[]>)],
                             modifiers: null)
                         ?? throw new InvalidOperationException(
                             $"{typeof(TResponse).Name} must expose a public static Fail(int, IDictionary<string, string[]>).");

        return errors => (TResponse)failMethod.Invoke(null, [400, errors])!;
    }
}