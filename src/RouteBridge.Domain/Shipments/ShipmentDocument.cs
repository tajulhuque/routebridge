using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Shipments;

public enum DocumentType { BillOfLading, ProofOfDelivery, RateConfirmation, Other }

public sealed class ShipmentDocument
{
    public ShipmentDocument(DocumentType type, string fileName, string storageKey, DateTime uploadedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(storageKey))
            throw new DomainRuleException("DocumentMetadataRequired", "Document file name and storage key are required.");
        if (uploadedAtUtc.Kind != DateTimeKind.Utc)
            throw new DomainRuleException("TimestampMustBeUtc", "Upload timestamp must be UTC.");
        Type = type;
        FileName = fileName.Trim();
        StorageKey = storageKey.Trim();
        UploadedAtUtc = uploadedAtUtc;
    }

    public DocumentType Type { get; }
    public string FileName { get; }
    public string StorageKey { get; }
    public DateTime UploadedAtUtc { get; }
}
