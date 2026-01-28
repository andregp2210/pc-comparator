using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PCComparator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedEquipmentData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB2Count", "USB3Count", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "NVIDIA GeForce GTX 770", 500, null, "Intel Celeron N3050", 2, 8m, 1, 2, 1m, 4, 2, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1, 8.1m },
                    { 2, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "NVIDIA GeForce GTX 960", 500, null, "AMD FX 4300", 2, 16m, 2, 2, 2m, 4, 3, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1, 12m },
                    { 3, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Radeon R7360", 450, null, "AMD Athlon Quad-Core APU Athlon 5150", 2, 8m, 2, 2, 3m, 4, 4, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 16m },
                    { 4, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "NVIDIA GeForce GTX 1080", 500, null, "AMD FX 8-Core Black Edition FX-8350", 2, 16m, 2, 2, 4m, 5, 4, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 13.8m }
                });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB2Count", "USB3Count", "USBCCount", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 5, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Radeon RX 480", 1000, null, "AMD FX 8-Core Black Edition FX-8370", 2, 32m, 3, 1, 750m, 2, 2, 1, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1, 7m });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB3Count", "USBCCount", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 6, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Radeon R9 380", 450, null, "Intel Core i7-6700K 4GHz", 2, 32m, 3, 2, 2m, 4, 2, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1, 6m });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB3Count", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 7, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "NVIDIA GeForce GTX 1080", 1000, null, "Intel Core i5-6400", 2, 8m, 2, 2, 2m, 8, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 15m });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB2Count", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 8, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "NVIDIA GeForce GTX 770", 750, null, "Intel Core i5-6400", 2, 16m, 3, 1, 500m, 4, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 8m });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB2Count", "USB3Count", "USBCCount", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 9, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "AMD FirePro W4100", 508, null, "Intel Core i7 Extreme Edition 3 GHz", 2, 2m, 2, 2, 2m, 10, 10, 10, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 1, 9m });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "CreatedAt", "GraphicsCardName", "PSUWatts", "PerformanceScore", "ProcessorName", "RAMUnit", "RAMValue", "StorageType", "StorageUnit", "StorageValue", "USB2Count", "USB3Count", "UpdatedAt", "WeightUnit", "WeightValue" },
                values: new object[] { 10, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Radeon RX 480", 700, null, "Intel Core i5-6400", 1, 512m, 1, 1, 80m, 4, 19, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Utc), 2, 22m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Equipment",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
