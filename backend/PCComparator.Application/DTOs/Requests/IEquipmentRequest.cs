using PCComparator.Domain.Enums;

namespace PCComparator.Application.DTOs.Requests;

public interface IEquipmentRequest
{
    decimal RAMValue { get; }
    RAMUnit RAMUnit { get; }
    decimal StorageValue { get; }
    StorageUnit StorageUnit { get; }
    StorageType StorageType { get; }
    int USB2Count { get; }
    int USB3Count { get; }
    int USBCCount { get; }
    decimal WeightValue { get; }
    WeightUnit WeightUnit { get; }
    int PSUWatts { get; }
    string ProcessorName { get; }
    string GraphicsCardName { get; }
}
