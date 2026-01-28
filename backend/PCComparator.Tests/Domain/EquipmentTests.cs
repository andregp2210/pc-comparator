using FluentAssertions;
using PCComparator.Domain.Entities;
using PCComparator.Domain.Enums;
using PCComparator.Tests.Helpers;

namespace PCComparator.Tests.Domain;

public class EquipmentTests
{
    // --- Create ---

    [Fact]
    public void Create_SetsAllProperties()
    {
        var equipment = Equipment.Create(
            ramValue: 16,
            ramUnit: RAMUnit.GB,
            storageValue: 512,
            storageUnit: StorageUnit.GB,
            storageType: StorageType.SSD,
            usb2Count: 2,
            usb3Count: 3,
            usbCCount: 1,
            weightValue: 5.5m,
            weightUnit: WeightUnit.Kg,
            psuWatts: 650,
            processorName: "Intel Core i7",
            graphicsCardName: "RTX 3070"
        );

        equipment.RAMValue.Should().Be(16);
        equipment.RAMUnit.Should().Be(RAMUnit.GB);
        equipment.StorageValue.Should().Be(512);
        equipment.StorageUnit.Should().Be(StorageUnit.GB);
        equipment.StorageType.Should().Be(StorageType.SSD);
        equipment.USB2Count.Should().Be(2);
        equipment.USB3Count.Should().Be(3);
        equipment.USBCCount.Should().Be(1);
        equipment.WeightValue.Should().Be(5.5m);
        equipment.WeightUnit.Should().Be(WeightUnit.Kg);
        equipment.PSUWatts.Should().Be(650);
        equipment.ProcessorName.Should().Be("Intel Core i7");
        equipment.GraphicsCardName.Should().Be("RTX 3070");
    }

    [Fact]
    public void Create_InitializesMetadata()
    {
        var before = DateTime.UtcNow;
        var equipment = EquipmentFactory.CreateDefault();
        var after = DateTime.UtcNow;

        equipment.IsDeleted.Should().BeFalse();
        equipment.PerformanceScore.Should().BeNull();
        equipment.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        equipment.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    // --- Update ---

    [Fact]
    public void Update_ModifiesProperties()
    {
        var equipment = EquipmentFactory.CreateDefault();

        equipment.Update(
            ramValue: 32,
            ramUnit: RAMUnit.GB,
            storageValue: 1,
            storageUnit: StorageUnit.TB,
            storageType: StorageType.HDD,
            usb2Count: 4,
            usb3Count: 4,
            usbCCount: 2,
            weightValue: 10,
            weightUnit: WeightUnit.Kg,
            psuWatts: 850,
            processorName: "AMD Ryzen 9",
            graphicsCardName: "RTX 4090"
        );

        equipment.RAMValue.Should().Be(32);
        equipment.StorageValue.Should().Be(1);
        equipment.StorageUnit.Should().Be(StorageUnit.TB);
        equipment.ProcessorName.Should().Be("AMD Ryzen 9");
    }

    [Fact]
    public void Update_UpdatesTimestamp()
    {
        var equipment = EquipmentFactory.CreateDefault();
        var createdAt = equipment.CreatedAt;

        // Small delay to ensure different timestamp
        Thread.Sleep(10);

        equipment.Update(
            ramValue: 32, ramUnit: RAMUnit.GB,
            storageValue: 1, storageUnit: StorageUnit.TB, storageType: StorageType.SSD,
            usb2Count: 0, usb3Count: 0, usbCCount: 0,
            weightValue: 1, weightUnit: WeightUnit.Kg,
            psuWatts: 100, processorName: "Test", graphicsCardName: "Test"
        );

        equipment.UpdatedAt.Should().BeOnOrAfter(createdAt);
        equipment.CreatedAt.Should().Be(createdAt);
    }

    // --- SoftDelete ---

    [Fact]
    public void SoftDelete_SetsIsDeletedTrue()
    {
        var equipment = EquipmentFactory.CreateDefault();

        equipment.SoftDelete();

        equipment.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void SoftDelete_UpdatesTimestamp()
    {
        var equipment = EquipmentFactory.CreateDefault();
        var before = equipment.UpdatedAt;

        Thread.Sleep(10);
        equipment.SoftDelete();

        equipment.UpdatedAt.Should().BeOnOrAfter(before);
    }

    // --- SetPerformanceScore ---

    [Fact]
    public void SetPerformanceScore_SetsScore()
    {
        var equipment = EquipmentFactory.CreateDefault();

        equipment.SetPerformanceScore(75.5m);

        equipment.PerformanceScore.Should().Be(75.5m);
    }

    [Fact]
    public void SetPerformanceScore_UpdatesTimestamp()
    {
        var equipment = EquipmentFactory.CreateDefault();
        var before = equipment.UpdatedAt;

        Thread.Sleep(10);
        equipment.SetPerformanceScore(50m);

        equipment.UpdatedAt.Should().BeOnOrAfter(before);
    }

    // --- GetRAMInGB ---

    [Fact]
    public void GetRAMInGB_GB_PassThrough()
    {
        var equipment = EquipmentFactory.CreateWithRAM(16, RAMUnit.GB);
        equipment.GetRAMInGB().Should().Be(16m);
    }

    [Fact]
    public void GetRAMInGB_MB_Converts()
    {
        var equipment = EquipmentFactory.CreateWithRAM(512, RAMUnit.MB);
        equipment.GetRAMInGB().Should().Be(512m / 1024m); // 0.5 GB
    }

    [Fact]
    public void GetRAMInGB_1024MB_Equals1GB()
    {
        var equipment = EquipmentFactory.CreateWithRAM(1024, RAMUnit.MB);
        equipment.GetRAMInGB().Should().Be(1m);
    }

    // --- GetStorageInGB ---

    [Fact]
    public void GetStorageInGB_GB_PassThrough()
    {
        var equipment = EquipmentFactory.CreateWithStorage(512, StorageUnit.GB, StorageType.SSD);
        equipment.GetStorageInGB().Should().Be(512m);
    }

    [Fact]
    public void GetStorageInGB_TB_Converts()
    {
        var equipment = EquipmentFactory.CreateWithStorage(2, StorageUnit.TB, StorageType.SSD);
        equipment.GetStorageInGB().Should().Be(2048m);
    }

    // --- GetWeightInKg ---

    [Fact]
    public void GetWeightInKg_Kg_PassThrough()
    {
        var equipment = EquipmentFactory.CreateWithWeight(5, WeightUnit.Kg);
        equipment.GetWeightInKg().Should().Be(5m);
    }

    [Fact]
    public void GetWeightInKg_Lb_Converts()
    {
        var equipment = EquipmentFactory.CreateWithWeight(10, WeightUnit.Lb);
        equipment.GetWeightInKg().Should().BeApproximately(10m * 0.453592m, 0.001m);
    }
}
