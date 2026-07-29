using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace RouteBridge.Infrastructure.Persistence.Migrations;

[DbContext(typeof(RouteBridgeDbContext))]
sealed partial class RouteBridgeDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => BuildCurrentModel(modelBuilder);

    internal static void BuildCurrentModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.10")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
        Phase3SnapshotModel.Configure(modelBuilder);
    }
}
