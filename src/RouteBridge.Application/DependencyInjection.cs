using Microsoft.Extensions.DependencyInjection;
using RouteBridge.Application.Operations;

namespace RouteBridge.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<OperationsService>();
        return services;
    }
}
