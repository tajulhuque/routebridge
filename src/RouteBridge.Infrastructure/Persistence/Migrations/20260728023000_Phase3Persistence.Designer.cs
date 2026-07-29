using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RouteBridge.Infrastructure.Persistence.Migrations;

[DbContext(typeof(RouteBridgeDbContext))]
[Migration("20260728023000_Phase3Persistence")]
partial class Phase3Persistence
{
    protected override void BuildTargetModel(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder) =>
        RouteBridgeDbContextModelSnapshot.BuildCurrentModel(modelBuilder);
}
