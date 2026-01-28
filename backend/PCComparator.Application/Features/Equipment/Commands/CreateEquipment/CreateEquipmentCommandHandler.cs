using MediatR;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;

namespace PCComparator.Application.Features.Equipment.Commands.CreateEquipment;

public class CreateEquipmentCommandHandler : IRequestHandler<CreateEquipmentCommand, EquipmentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IScoringService _scoringService;
    private readonly ICacheService _cacheService;

    public CreateEquipmentCommandHandler(
        IApplicationDbContext context,
        IScoringService scoringService,
        ICacheService cacheService)
    {
        _context = context;
        _scoringService = scoringService;
        _cacheService = cacheService;
    }

    public async Task<EquipmentResponse> Handle(CreateEquipmentCommand request, CancellationToken cancellationToken)
    {
        var equipment = Domain.Entities.Equipment.Create(
            ramValue: request.RAMValue,
            ramUnit: request.RAMUnit,
            storageValue: request.StorageValue,
            storageUnit: request.StorageUnit,
            storageType: request.StorageType,
            usb2Count: request.USB2Count,
            usb3Count: request.USB3Count,
            usbCCount: request.USBCCount,
            weightValue: request.WeightValue,
            weightUnit: request.WeightUnit,
            psuWatts: request.PSUWatts,
            processorName: request.ProcessorName,
            graphicsCardName: request.GraphicsCardName
        );

        // Calculate and set performance score
        var performanceScore = _scoringService.CalculatePerformanceScore(equipment);
        equipment.SetPerformanceScore(performanceScore);

        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate list cache after creating equipment
        _cacheService.RemoveByPrefix("equipment:list:");

        return new EquipmentResponse(
            Id: equipment.Id,
            RAMValue: equipment.RAMValue,
            RAMUnit: equipment.RAMUnit.ToString(),
            StorageValue: equipment.StorageValue,
            StorageUnit: equipment.StorageUnit.ToString(),
            StorageType: equipment.StorageType.ToString(),
            USB2Count: equipment.USB2Count,
            USB3Count: equipment.USB3Count,
            USBCCount: equipment.USBCCount,
            WeightValue: equipment.WeightValue,
            WeightUnit: equipment.WeightUnit.ToString(),
            PSUWatts: equipment.PSUWatts,
            ProcessorName: equipment.ProcessorName,
            GraphicsCardName: equipment.GraphicsCardName,
            RAMInGB: equipment.GetRAMInGB(),
            StorageInGB: equipment.GetStorageInGB(),
            WeightInKg: equipment.GetWeightInKg(),
            WeightDisplay: equipment.GetWeightDisplay(),
            PerformanceScore: equipment.PerformanceScore,
            CreatedAt: equipment.CreatedAt,
            UpdatedAt: equipment.UpdatedAt
        );
    }
}
