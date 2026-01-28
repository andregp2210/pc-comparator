using PCComparator.Domain.Enums;

namespace PCComparator.Domain.Entities;

public class Equipment
{
    public int Id { get; private set; }

    // RAM
    public decimal RAMValue { get; private set; }
    public RAMUnit RAMUnit { get; private set; }

    // Storage
    public decimal StorageValue { get; private set; }
    public StorageUnit StorageUnit { get; private set; }
    public StorageType StorageType { get; private set; }

    // USB Ports
    public int USB2Count { get; private set; }
    public int USB3Count { get; private set; }
    public int USBCCount { get; private set; }

    // Weight
    public decimal WeightValue { get; private set; }
    public WeightUnit WeightUnit { get; private set; }

    // Power Supply
    public int PSUWatts { get; private set; }

    // Components
    public string ProcessorName { get; private set; }
    public string GraphicsCardName { get; private set; }

    // Calculated field
    public decimal? PerformanceScore { get; private set; }

    // Metadata
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }

    // Constructor for EF Core
    private Equipment()
    {
        ProcessorName = string.Empty;
        GraphicsCardName = string.Empty;
    }

    // Factory method
    public static Equipment Create(
        decimal ramValue,
        RAMUnit ramUnit,
        decimal storageValue,
        StorageUnit storageUnit,
        StorageType storageType,
        int usb2Count,
        int usb3Count,
        int usbCCount,
        decimal weightValue,
        WeightUnit weightUnit,
        int psuWatts,
        string processorName,
        string graphicsCardName)
    {

        var equipment = new Equipment
        {
            RAMValue = ramValue,
            RAMUnit = ramUnit,
            StorageValue = storageValue,
            StorageUnit = storageUnit,
            StorageType = storageType,
            USB2Count = usb2Count,
            USB3Count = usb3Count,
            USBCCount = usbCCount,
            WeightValue = weightValue,
            WeightUnit = weightUnit,
            PSUWatts = psuWatts,
            ProcessorName = processorName,
            GraphicsCardName = graphicsCardName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false,
        };

        return equipment;
    }

    // Business methods
    public void Update(
        decimal ramValue,
        RAMUnit ramUnit,
        decimal storageValue,
        StorageUnit storageUnit,
        StorageType storageType,
        int usb2Count,
        int usb3Count,
        int usbCCount,
        decimal weightValue,
        WeightUnit weightUnit,
        int psuWatts,
        string processorName,
        string graphicsCardName)
    {
        RAMValue = ramValue;
        RAMUnit = ramUnit;
        StorageValue = storageValue;
        StorageUnit = storageUnit;
        StorageType = storageType;
        USB2Count = usb2Count;
        USB3Count = usb3Count;
        USBCCount = usbCCount;
        WeightValue = weightValue;
        WeightUnit = weightUnit;
        PSUWatts = psuWatts;
        ProcessorName = processorName;
        GraphicsCardName = graphicsCardName;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetPerformanceScore(decimal score)
    {
        PerformanceScore = score;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    // Helper methods for normalized values (for comparison algorithm)
    public decimal GetRAMInGB()
    {
        return RAMUnit switch
        {
            RAMUnit.GB => RAMValue,
            RAMUnit.MB => RAMValue / 1024m,
            RAMUnit.TB => RAMValue * 1024m,
            _ => throw new InvalidOperationException($"Unknown RAM unit: {RAMUnit}")
        };
    }

    public decimal GetStorageInGB()
    {
        return StorageUnit switch
        {
            StorageUnit.GB => StorageValue,
            StorageUnit.TB => StorageValue * 1024m,
            _ => throw new InvalidOperationException($"Unknown storage unit: {StorageUnit}")
        };
    }

    public decimal GetWeightInKg()
    {
        return WeightUnit switch
        {
            WeightUnit.Kg => WeightValue,
            WeightUnit.Lb => WeightValue * 0.453592m,
            _ => throw new InvalidOperationException($"Unknown weight unit: {WeightUnit}")
        };
    }

    public string GetWeightDisplay()
    {
        if (WeightUnit == WeightUnit.Kg)
        {
            decimal lb = WeightValue / 0.453592m;
            return $"{WeightValue:F2} kg ({lb:F2} lb)";
        }
        else
        {
            decimal kg = WeightValue * 0.453592m;
            return $"{WeightValue:F2} lb ({kg:F2} kg)";
        }
    }
}
