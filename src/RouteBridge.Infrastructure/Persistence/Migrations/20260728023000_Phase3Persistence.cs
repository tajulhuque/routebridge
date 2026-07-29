using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable CA1861

namespace RouteBridge.Infrastructure.Persistence.Migrations;

public partial class Phase3Persistence : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Carriers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                MotorCarrierNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                InsuranceExpirationDate = table.Column<DateOnly>(type: "date", nullable: false),
                EquipmentTypes = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Carriers", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Customers", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Shipments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ReferenceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                EquipmentType = table.Column<int>(type: "int", nullable: false),
                CustomerCharge = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CarrierPay = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                InvoicedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                InvoiceCustomerAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shipments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Shipments_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CarrierAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CarrierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TenderedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ClosedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CarrierAssignments", x => x.Id);
                table.ForeignKey("FK_CarrierAssignments_Carriers_CarrierId", x => x.CarrierId,
                    "Carriers", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_CarrierAssignments_Shipments_ShipmentId", x => x.ShipmentId,
                    "Shipments", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ShipmentCharges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                CustomerAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CarrierAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentCharges", x => x.Id);
                table.ForeignKey("FK_ShipmentCharges_Shipments_ShipmentId", x => x.ShipmentId,
                    "Shipments", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ShipmentDocuments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                UploadedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentDocuments", x => x.Id);
                table.ForeignKey("FK_ShipmentDocuments_Shipments_ShipmentId", x => x.ShipmentId,
                    "Shipments", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ShipmentStops",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Sequence = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                ScheduledUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ActualArrivalUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                ActualDepartureUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShipmentStops", x => x.Id);
                table.ForeignKey("FK_ShipmentStops_Shipments_ShipmentId", x => x.ShipmentId,
                    "Shipments", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_CarrierAssignments_CarrierId", "CarrierAssignments", "CarrierId");
        migrationBuilder.CreateIndex("IX_CarrierAssignments_ShipmentId_Status", "CarrierAssignments",
            new[] { "ShipmentId", "Status" });
        migrationBuilder.CreateIndex("IX_Carriers_MotorCarrierNumber", "Carriers", "MotorCarrierNumber",
            unique: true, filter: "[MotorCarrierNumber] IS NOT NULL");
        migrationBuilder.CreateIndex("IX_Customers_Name", "Customers", "Name");
        migrationBuilder.CreateIndex("IX_ShipmentCharges_ShipmentId", "ShipmentCharges", "ShipmentId");
        migrationBuilder.CreateIndex("IX_ShipmentDocuments_ShipmentId", "ShipmentDocuments", "ShipmentId");
        migrationBuilder.CreateIndex("IX_ShipmentDocuments_StorageKey", "ShipmentDocuments", "StorageKey", unique: true);
        migrationBuilder.CreateIndex("IX_Shipments_CustomerId", "Shipments", "CustomerId");
        migrationBuilder.CreateIndex("IX_Shipments_ReferenceNumber", "Shipments", "ReferenceNumber", unique: true);
        migrationBuilder.CreateIndex("IX_ShipmentStops_ShipmentId_Sequence", "ShipmentStops",
            new[] { "ShipmentId", "Sequence" }, unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("CarrierAssignments");
        migrationBuilder.DropTable("ShipmentCharges");
        migrationBuilder.DropTable("ShipmentDocuments");
        migrationBuilder.DropTable("ShipmentStops");
        migrationBuilder.DropTable("Carriers");
        migrationBuilder.DropTable("Shipments");
        migrationBuilder.DropTable("Customers");
    }
}
#pragma warning restore CA1861
