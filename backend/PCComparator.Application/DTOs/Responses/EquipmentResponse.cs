using PCComparator.Domain.Enums;
using System.Text.Json.Serialization;

namespace PCComparator.Application.DTOs.Responses;

public record EquipmentResponse(
    int Id,
    decimal RAMValue,
    string RAMUnit,
    decimal StorageValue,
    string StorageUnit,
    string StorageType,
    [property: JsonPropertyName("usb2Count")] int USB2Count,
    [property: JsonPropertyName("usb3Count")] int USB3Count,
    [property: JsonPropertyName("usbCCount")] int USBCCount,
    decimal WeightValue,
    string WeightUnit,
    int PSUWatts,
    string ProcessorName,
    string GraphicsCardName,
    decimal RAMInGB,
    decimal StorageInGB,
    decimal WeightInKg,
    string WeightDisplay,
    decimal? PerformanceScore,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
