using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RouteBridge.Application.Persistence;
using RouteBridge.Infrastructure.Persistence;

namespace RouteBridge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["Database:Provider"] ?? "SqlServer";
        if (provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
        {
            var databaseName = configuration["Database:Name"] ?? "RouteBridgeDemo";
            services.AddSingleton<InMemoryDatabaseRoot>();
            services.AddDbContext<RouteBridgeDbContext>((serviceProvider, options) =>
                options.UseInMemoryDatabase(
                    databaseName,
                    serviceProvider.GetRequiredService<InMemoryDatabaseRoot>()));
        }
        else if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = configuration.GetConnectionString("RouteBridge")
                ?? throw new InvalidOperationException(
                    "Connection string 'RouteBridge' is not configured.");
            services.AddDbContext<RouteBridgeDbContext>(options =>
                options.UseSqlServer(
                    connectionString,
                    sqlOptions => sqlOptions.MigrationsAssembly(typeof(RouteBridgeDbContext).Assembly)));
        }
        else
        {
            throw new InvalidOperationException(
                $"Database provider '{provider}' is not supported. Use 'SqlServer' or 'InMemory'.");
        }
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICarrierRepository, CarrierRepository>();
        services.AddScoped<IShipmentRepository, ShipmentRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<RouteBridgeDbContext>());
        services.AddScoped<DevelopmentDataSeeder>();

        var healthChecks = services.AddHealthChecks();
        if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            healthChecks.AddDbContextCheck<RouteBridgeDbContext>("sqlserver", tags: ["ready"]);
        else
            healthChecks.AddCheck("in-memory", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(),
                tags: ["ready"]);

        return services;
    }
}
