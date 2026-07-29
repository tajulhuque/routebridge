using Microsoft.EntityFrameworkCore;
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
        var connectionString = configuration.GetConnectionString("RouteBridge")
            ?? throw new InvalidOperationException(
                "Connection string 'RouteBridge' is not configured.");

        services.AddDbContext<RouteBridgeDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(RouteBridgeDbContext).Assembly)));
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICarrierRepository, CarrierRepository>();
        services.AddScoped<IShipmentRepository, ShipmentRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<RouteBridgeDbContext>());
        services.AddScoped<DevelopmentDataSeeder>();

        services.AddHealthChecks()
            .AddDbContextCheck<RouteBridgeDbContext>("sqlserver", tags: ["ready"]);

        return services;
    }
}
