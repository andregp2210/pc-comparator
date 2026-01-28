using PCComparator.Domain.Enums;

namespace PCComparator.Application.DTOs.Requests;

public record UpdateEquipmentRequest(
    decimal RAMValue,
    RAMUnit RAMUnit,
    decimal StorageValue,
    StorageUnit StorageUnit,
    StorageType StorageType,
    int USB2Count,
    int USB3Count,
    int USBCCount,
    decimal WeightValue,
    WeightUnit WeightUnit,
    int PSUWatts,
    string ProcessorName,
    string GraphicsCardName
) : IEquipmentRequest;
