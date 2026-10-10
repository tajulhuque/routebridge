namespace RouteBridge.Domain.Shipments;

public sealed class ShipmentActivity
{
    private ShipmentActivity() { Action = null!; }
    internal ShipmentActivity(string action, int? stopSequence, DateTime occurredUtc, DateTime recordedUtc)
    {
        Id = Guid.NewGuid(); Action = action; StopSequence = stopSequence;
        OccurredUtc = occurredUtc; RecordedUtc = recordedUtc;
    }
    public Guid Id { get; }
    public string Action { get; }
    public int? StopSequence { get; }
    public DateTime OccurredUtc { get; }
    public DateTime RecordedUtc { get; }
}
