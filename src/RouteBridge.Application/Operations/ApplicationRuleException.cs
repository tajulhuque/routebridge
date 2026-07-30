namespace RouteBridge.Application.Operations;

public sealed class ApplicationRuleException(string code, string message) : InvalidOperationException(message)
{
    public string Code { get; } = code;
}
