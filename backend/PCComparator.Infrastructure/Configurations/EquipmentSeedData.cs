using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;

namespace PCComparator.Infrastructure.Configurations;

public static class EquipmentSeedData
{
    public static void SeedData(this EntityTypeBuilder<Equipment> builder)
    {
        // Note: Using reflection to set private properties for seeding
        var equipmentData = new[]
        {
            new
            {
                Id = 1,
                RAMValue = 8m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 1m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.SSD,
                USB2Count = 4,
                USB3Count = 2,
                USBCCount = 0,
                WeightValue = 8.1m,
                WeightUnit = WeightUnit.Kg,
                PSUWatts = 500,
                ProcessorName = "Intel Celeron N3050",
                GraphicsCardName = "NVIDIA GeForce GTX 770",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 2,
                RAMValue = 16m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 2m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.HDD,
                USB2Count = 4,
                USB3Count = 3,
                USBCCount = 0,
                WeightValue = 12m,
                WeightUnit = WeightUnit.Kg,
                PSUWatts = 500,
                ProcessorName = "AMD FX 4300",
                GraphicsCardName = "NVIDIA GeForce GTX 960",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 3,
                RAMValue = 8m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 3m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.HDD,
                USB2Count = 4,
                USB3Count = 4,
                USBCCount = 0,
                WeightValue = 16m,
                WeightUnit = WeightUnit.Lb,
                PSUWatts = 450,
                ProcessorName = "AMD Athlon Quad-Core APU Athlon 5150",
                GraphicsCardName = "Radeon R7360",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 4,
                RAMValue = 16m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 4m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.HDD,
                USB2Count = 5,
                USB3Count = 4,
                USBCCount = 0,
                WeightValue = 13.8m,
                WeightUnit = WeightUnit.Lb,
                PSUWatts = 500,
                ProcessorName = "AMD FX 8-Core Black Edition FX-8350",
                GraphicsCardName = "NVIDIA GeForce GTX 1080",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 5,
                RAMValue = 32m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 750m,
                StorageUnit = StorageUnit.GB,
                StorageType = StorageType.SDD,
                USB2Count = 2,
                USB3Count = 2,
                USBCCount = 1,
                WeightValue = 7m,
                WeightUnit = WeightUnit.Kg,
                PSUWatts = 1000,
                ProcessorName = "AMD FX 8-Core Black Edition FX-8370",
                GraphicsCardName = "Radeon RX 480",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 6,
                RAMValue = 32m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 2m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.SDD,
                USB2Count = 0,
                USB3Count = 4,
                USBCCount = 2,
                WeightValue = 6m,
                WeightUnit = WeightUnit.Kg,
                PSUWatts = 450,
                ProcessorName = "Intel Core i7-6700K 4GHz",
                GraphicsCardName = "Radeon R9 380",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 7,
                RAMValue = 8m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 2m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.HDD,
                USB2Count = 0,
                USB3Count = 8,
                USBCCount = 0,
                WeightValue = 15m,
                WeightUnit = WeightUnit.Lb,
                PSUWatts = 1000,
                ProcessorName = "Intel Core i5-6400",
                GraphicsCardName = "NVIDIA GeForce GTX 1080",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 8,
                RAMValue = 16m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 500m,
                StorageUnit = StorageUnit.GB,
                StorageType = StorageType.SDD,
                USB2Count = 4,
                USB3Count = 0,
                USBCCount = 0,
                WeightValue = 8m,
                WeightUnit = WeightUnit.Lb,
                PSUWatts = 750,
                ProcessorName = "Intel Core i5-6400",
                GraphicsCardName = "NVIDIA GeForce GTX 770",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 9,
                RAMValue = 2m,
                RAMUnit = RAMUnit.GB,
                StorageValue = 2m,
                StorageUnit = StorageUnit.TB,
                StorageType = StorageType.HDD,
                USB2Count = 10,
                USB3Count = 10,
                USBCCount = 10,
                WeightValue = 9m,
                WeightUnit = WeightUnit.Kg,
                PSUWatts = 508,
                ProcessorName = "Intel Core i7 Extreme Edition 3 GHz",
                GraphicsCardName = "AMD FirePro W4100",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            },
            new
            {
                Id = 10,
                RAMValue = 512m,
                RAMUnit = RAMUnit.MB,
                StorageValue = 80m,
                StorageUnit = StorageUnit.GB,
                StorageType = StorageType.SSD,
                USB2Count = 4,
                USB3Count = 19,
                USBCCount = 0,
                WeightValue = 22m,
                WeightUnit = WeightUnit.Lb,
                PSUWatts = 700,
                ProcessorName = "Intel Core i5-6400",
                GraphicsCardName = "Radeon RX 480",
                PerformanceScore = (decimal?)null,
                CreatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 1, 26, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            }
        };

        builder.HasData(equipmentData);
    }
}
