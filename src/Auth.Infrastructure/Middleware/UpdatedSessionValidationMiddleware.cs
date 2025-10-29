using Auth.Applicaton.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Auth.Infrastructure.Middleware;
public class UpdatedSessionValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<UpdatedSessionValidationMiddleware> _logger;

    public UpdatedSessionValidationMiddleware(
        RequestDelegate next,
        IServiceProvider serviceProvider,
        ILogger<UpdatedSessionValidationMiddleware> logger)
    {
        _next = next;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {

        if (ShouldSkipValidation(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var sessionId = context.User.FindFirst("session_id")?.Value;

            if (!string.IsNullOrEmpty(sessionId) && Guid.TryParse(sessionId, out var sessionGuid))
            {
                using var scope = _serviceProvider.CreateScope();
                var sessionService = scope.ServiceProvider.GetRequiredService<ISessionService>();

                var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
                if (authHeader != null && authHeader.StartsWith("Bearer "))
                {
                    var token = authHeader.Substring("Bearer ".Length).Trim();
                    var jwtService = scope.ServiceProvider.GetRequiredService<IJwtService>();
                    var sessionToken = jwtService.ExtractSessionIdFromToken(token);

                    if (!string.IsNullOrEmpty(sessionToken))
                    {
                        var isValid = await sessionService.ValidateSessionAsync(sessionToken);
                        if (!isValid.IsSuccess)
                        {
                            _logger.LogWarning("Invalid session detected for user {UserId}: {Reason}",
                                context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, isValid.Message);

                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";

                            var errorResponse = new
                            {
                                error = "session_expired",
                                message = "Oturumunuz sona ermiş veya başka bir cihazdan giriş yapılmış. Lütfen tekrar giriş yapın."
                            };

                            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorResponse));
                            return;
                        }


                        await sessionService.UpdateSessionActivityAsync(sessionToken);
                    }
                }
            }
        }

        await _next(context);
    }

    private static bool ShouldSkipValidation(PathString path)
    {
        var skipPaths = new[]
        {
            "/api/auth/login",
            "/api/auth/login-enhanced",
            "/api/auth/refresh",
            "/api/password/request-reset",
            "/api/password/reset",
            "/health",
            "/scalar"
        };

        return skipPaths.Any(skipPath => path.StartsWithSegments(skipPath, StringComparison.OrdinalIgnoreCase));
    }
}
