using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Metadata;
using RouteBridge.Infrastructure.Persistence;
using Xunit;

namespace RouteBridge.IntegrationTests;

public sealed class SqlServerDatabaseFixture : IAsyncLifetime
{
    private readonly string _databaseName = $"RouteBridgeTests_{Guid.NewGuid():N}";

    public string ConnectionString =>
        $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;TrustServerCertificate=True";

    public RouteBridgeDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RouteBridgeDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;
        return new RouteBridgeDbContext(options);
    }

    public async ValueTask InitializeAsync()
    {
        await using var context = CreateContext();
        var migrations = context.GetService<IMigrationsAssembly>();
        var initializer = context.GetService<IModelRuntimeInitializer>();
        var snapshotModel = initializer.Initialize(migrations.ModelSnapshot!.Model, designTime: true);
        var differences = context.GetService<IMigrationsModelDiffer>().GetDifferences(
            snapshotModel.GetRelationalModel(),
            context.GetService<IDesignTimeModel>().Model.GetRelationalModel());
        if (differences.Count > 0)
            throw new InvalidOperationException(string.Join(Environment.NewLine,
                differences.Select(x =>
                {
                    var type = x.GetType();
                    var table = type.GetProperty("Table")?.GetValue(x);
                    var name = type.GetProperty("Name")?.GetValue(x);
                    return $"{type.Name}: {table}.{name}";
                })));
        await context.Database.MigrateAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        var builder = new SqlConnectionStringBuilder(ConnectionString)
        {
            InitialCatalog = "master",
        };

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF DB_ID(N'{_databaseName}') IS NOT NULL
            BEGIN
                ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{_databaseName}];
            END
            """;
        await command.ExecuteNonQueryAsync();
    }
}
