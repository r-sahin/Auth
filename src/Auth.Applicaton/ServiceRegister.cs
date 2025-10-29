using Auth.Applicaton.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Applicaton;
public static class ServiceRegister
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ServiceRegister).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(PermissionBehavior<,>));
        });
        services.AddValidatorsFromAssembly(typeof(ServiceRegister).Assembly);
        return services;
    }
}
