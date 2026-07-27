namespace RouteBridge.Infrastructure.Persistence;

public sealed class SystemSetting
{
    public required string Key { get; init; }

    public required string Value { get; set; }
}
