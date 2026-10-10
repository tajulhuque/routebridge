using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Customers;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Infrastructure.Persistence;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.IsActive);
        builder.HasIndex(x => x.Name);
    }
}

internal sealed class CarrierConfiguration : IEntityTypeConfiguration<Carrier>
{
    public void Configure(EntityTypeBuilder<Carrier> builder)
    {
        builder.ToTable("Carriers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.MotorCarrierNumber).HasMaxLength(20);
        builder.Property(x => x.IsActive);
        builder.Property(x => x.InsuranceExpirationDate);
        builder.HasIndex(x => x.MotorCarrierNumber).IsUnique()
            .HasFilter("[MotorCarrierNumber] IS NOT NULL");

        var equipment = builder.Property<HashSet<EquipmentType>>("_equipmentTypes")
            .HasColumnName("EquipmentTypes")
            .HasMaxLength(100)
            .IsRequired()
            .HasConversion(
                value => string.Join(",", value.Order()),
                value => value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Enum.Parse<EquipmentType>)
                    .ToHashSet());
        equipment.Metadata.SetValueComparer(new ValueComparer<HashSet<EquipmentType>>(
            (left, right) => left != null && right != null && left.SetEquals(right),
            value => value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
            value => value.ToHashSet()));
    }
}

internal sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("Shipments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ReferenceNumber).HasMaxLength(30).IsRequired();
        builder.Property(x => x.CustomerId);
        builder.Property(x => x.EquipmentType);
        builder.Property(x => x.Status);
        builder.HasIndex(x => x.ReferenceNumber).IsUnique();
        builder.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.CustomerId);
        builder.Property(x => x.CustomerCharge).HasPrecision(18, 2);
        builder.Property(x => x.CarrierPay).HasPrecision(18, 2);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(x => x.ExecutionVersion).IsConcurrencyToken();
        builder.OwnsMany(x => x.Activities, activities =>
        {
            activities.ToTable("ShipmentActivities");
            activities.WithOwner().HasForeignKey("ShipmentId");
            activities.HasKey(x => x.Id);
            activities.Property(x => x.Id).ValueGeneratedNever();
            activities.Property(x => x.Action).HasMaxLength(40).IsRequired();
            activities.Property(x => x.StopSequence);
            activities.Property(x => x.OccurredUtc);
            activities.Property(x => x.RecordedUtc);
            activities.HasIndex("ShipmentId");
        });
        builder.Ignore(x => x.InvoiceableAmount);
        builder.Ignore(x => x.Invoice);
        builder.Property<DateTime?>("_invoicedAtUtc").HasColumnName("InvoicedAtUtc");
        builder.Property<decimal?>("_invoiceCustomerAmount").HasColumnName("InvoiceCustomerAmount")
            .HasPrecision(18, 2);

        builder.OwnsMany(x => x.Stops, stops =>
        {
            stops.ToTable("ShipmentStops");
            stops.WithOwner().HasForeignKey("ShipmentId");
            stops.HasKey(x => x.Id);
            stops.Property(x => x.Id).ValueGeneratedNever();
            stops.Property(x => x.Sequence);
            stops.Property(x => x.Type);
            stops.Property(x => x.ScheduledUtc);
            stops.Property(x => x.Status);
            stops.Property(x => x.ActualArrivalUtc);
            stops.Property(x => x.ActualDepartureUtc);
            stops.HasIndex("ShipmentId", nameof(ShipmentStop.Sequence)).IsUnique();
        });

        builder.OwnsMany(x => x.Assignments, assignments =>
        {
            assignments.ToTable("CarrierAssignments");
            assignments.WithOwner().HasForeignKey("ShipmentId");
            assignments.HasKey(x => x.Id);
            assignments.Property(x => x.Id).ValueGeneratedNever();
            assignments.Property(x => x.CarrierId);
            assignments.Property(x => x.TenderedAtUtc);
            assignments.Property(x => x.Status);
            assignments.Property(x => x.ClosedAtUtc);
            assignments.HasIndex("ShipmentId", nameof(CarrierAssignment.Status));
            assignments.HasIndex(x => x.CarrierId);
            assignments.HasOne<Carrier>().WithMany().HasForeignKey(x => x.CarrierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.OwnsMany(x => x.Charges, charges =>
        {
            charges.ToTable("ShipmentCharges");
            charges.WithOwner().HasForeignKey("ShipmentId");
            charges.HasKey(x => x.Id);
            charges.Property(x => x.Id).ValueGeneratedNever();
            charges.Property(x => x.Type);
            charges.Property(x => x.CustomerAmount).HasPrecision(18, 2);
            charges.Property(x => x.CarrierAmount).HasPrecision(18, 2);
            charges.HasIndex("ShipmentId");
        });

        builder.OwnsMany(x => x.Documents, documents =>
        {
            documents.ToTable("ShipmentDocuments");
            documents.WithOwner().HasForeignKey("ShipmentId");
            documents.HasKey(x => x.Id);
            documents.Property(x => x.Id).ValueGeneratedNever();
            documents.Property(x => x.Type);
            documents.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            documents.Property(x => x.StorageKey).HasMaxLength(500).IsRequired();
            documents.Property(x => x.UploadedAtUtc);
            documents.HasIndex("ShipmentId");
            documents.HasIndex(x => x.StorageKey).IsUnique();
        });
    }
}
