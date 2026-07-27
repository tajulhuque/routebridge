using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RouteBridge.Infrastructure.Persistence;

namespace RouteBridge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RouteBridge")
            ?? throw new InvalidOperationException(
                "Connection string 'RouteBridge' is not configured.");

        services.AddDbContext<RouteBridgeDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(RouteBridgeDbContext).Assembly)));

        services.AddHealthChecks()
            .AddDbContextCheck<RouteBridgeDbContext>("sqlserver", tags: ["ready"]);

        return services;
    }
}
