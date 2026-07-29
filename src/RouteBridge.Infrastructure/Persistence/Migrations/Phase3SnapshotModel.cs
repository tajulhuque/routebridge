using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RouteBridge.Domain.Carriers;
using RouteBridge.Domain.Customers;
using RouteBridge.Domain.Shipments;

namespace RouteBridge.Infrastructure.Persistence.Migrations;

// This is deliberately frozen at Phase 3. Future migrations compare the live model
// with this definition, so do not replace it with a call to the live configurations.
internal static class Phase3SnapshotModel
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemSetting>(builder =>
        {
            builder.ToTable("SystemSettings");
            builder.HasKey(x => x.Key);
            builder.Property(x => x.Key).HasMaxLength(100);
            builder.Property(x => x.Value).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<Customer>(builder =>
        {
            builder.ToTable("Customers");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.IsActive);
            builder.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<Carrier>(builder =>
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
        });

        modelBuilder.Entity<Shipment>(builder =>
        {
            builder.ToTable("Shipments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ReferenceNumber).HasMaxLength(30).IsRequired();
            builder.Property(x => x.CustomerId);
            builder.Property(x => x.EquipmentType);
            builder.Property(x => x.Status);
            builder.Property(x => x.CustomerCharge).HasPrecision(18, 2);
            builder.Property(x => x.CarrierPay).HasPrecision(18, 2);
            builder.Property<byte[]>("RowVersion").IsRowVersion();
            builder.Ignore(x => x.InvoiceableAmount);
            builder.Ignore(x => x.Invoice);
            builder.Property<DateTime?>("_invoicedAtUtc").HasColumnName("InvoicedAtUtc");
            builder.Property<decimal?>("_invoiceCustomerAmount").HasColumnName("InvoiceCustomerAmount")
                .HasPrecision(18, 2);
            builder.HasIndex(x => x.ReferenceNumber).IsUnique();
            builder.HasIndex(x => x.CustomerId);
            builder.HasOne<Customer>().WithMany().HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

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
        });

        var utc = new ValueConverter<DateTime, DateTime>(
            value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        var nullableUtc = new ValueConverter<DateTime?, DateTime?>(
            value => value,
            value => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        foreach (var property in entityType.GetProperties())
        {
            if (property.ClrType == typeof(DateTime)) property.SetValueConverter(utc);
            else if (property.ClrType == typeof(DateTime?)) property.SetValueConverter(nullableUtc);
        }
    }
}
