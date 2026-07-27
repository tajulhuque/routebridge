using Microsoft.EntityFrameworkCore;

namespace RouteBridge.Infrastructure.Persistence;

public sealed class RouteBridgeDbContext(DbContextOptions<RouteBridgeDbContext> options)
    : DbContext(options)
{
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemSetting>(builder =>
        {
            builder.ToTable("SystemSettings");
            builder.HasKey(setting => setting.Key);
            builder.Property(setting => setting.Key).HasMaxLength(100);
            builder.Property(setting => setting.Value).HasMaxLength(500);
        });
    }
}
