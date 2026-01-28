using MediatR;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Domain.Enums;

namespace PCComparator.Application.Features.Equipment.Commands.UpdateEquipment;

public record UpdateEquipmentCommand(
    int Id,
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
) : IRequest<EquipmentResponse>;
