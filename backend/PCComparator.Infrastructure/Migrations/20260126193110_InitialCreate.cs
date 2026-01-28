using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCComparator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RAMValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    RAMUnit = table.Column<int>(type: "int", nullable: false),
                    StorageValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    StorageUnit = table.Column<int>(type: "int", nullable: false),
                    StorageType = table.Column<int>(type: "int", nullable: false),
                    USB2Count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    USB3Count = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    USBCCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    WeightValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    WeightUnit = table.Column<int>(type: "int", nullable: false),
                    PSUWatts = table.Column<int>(type: "int", nullable: false),
                    ProcessorName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GraphicsCardName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PerformanceScore = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Id);
                    table.CheckConstraint("CK_Equipment_PSUWatts", "[PSUWatts] > 0");
                    table.CheckConstraint("CK_Equipment_RAMValue", "[RAMValue] > 0");
                    table.CheckConstraint("CK_Equipment_StorageValue", "[StorageValue] > 0");
                    table.CheckConstraint("CK_Equipment_USB2Count", "[USB2Count] >= 0");
                    table.CheckConstraint("CK_Equipment_USB3Count", "[USB3Count] >= 0");
                    table.CheckConstraint("CK_Equipment_USBCCount", "[USBCCount] >= 0");
                    table.CheckConstraint("CK_Equipment_WeightValue", "[WeightValue] > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_IsDeleted",
                table: "Equipment",
                column: "IsDeleted",
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_PerformanceScore",
                table: "Equipment",
                column: "PerformanceScore");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_RAMValue",
                table: "Equipment",
                column: "RAMValue");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_StorageType",
                table: "Equipment",
                column: "StorageType");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_WeightValue",
                table: "Equipment",
                column: "WeightValue");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Equipment");
        }
    }
}
