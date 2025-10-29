using Auth.Applicaton.Attributes;
using Auth.Applicaton.Services;
using Auth.Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Auth.Applicaton.Behaviors;

public class PermissionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IPermissionService _permissionService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PermissionBehavior(IPermissionService permissionService, IHttpContextAccessor httpContextAccessor)
    {
        _permissionService = permissionService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var user = _httpContextAccessor.HttpContext?.User;

        var permissionAttribute = typeof(TRequest).GetCustomAttributes(typeof(RequirePermissionAttribute), false)
            .FirstOrDefault() as RequirePermissionAttribute;

        if (permissionAttribute == null)
        {
            return await next();
        }

        if (user == null || !user.Identity!.IsAuthenticated)
        {
            return CreateUnauthorizedResult<TResponse>("User is not authenticated");
        }

        var hasPermission = await _permissionService.HasPermissionAsync(user, permissionAttribute.Permission);

        if (!hasPermission)
        {
            throw new PermissionDeniedException($"User does not have required permission: {permissionAttribute.Permission}");
        }

        return await next();
    }

    private static TResponse CreateUnauthorizedResult<TResponse>(string message)
    {
        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(TResponse).GetGenericArguments()[0];
            var failureMethod = typeof(Result).GetMethod(nameof(Result.Failure), new[] { typeof(string) })!
                .MakeGenericMethod(resultType);

            return (TResponse)failureMethod.Invoke(null, new object[] { message })!;
        }

        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(message);
        }

        throw new UnauthorizedAccessException(message);
    }

    private static TResponse CreateForbiddenResult<TResponse>(string message)
    {
        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = typeof(TResponse).GetGenericArguments()[0];
            var failureMethod = typeof(Result).GetMethod(nameof(Result.Failure), new[] { typeof(string) })!
                .MakeGenericMethod(resultType);

            return (TResponse)failureMethod.Invoke(null, new object[] { message })!;
        }
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(message);
        }

        throw new PermissionDeniedException(message);
    }
}

public class PermissionDeniedException : Exception
{
    public PermissionDeniedException(string message = "Permission denied") : base(message) { }
}