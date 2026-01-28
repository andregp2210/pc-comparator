using MediatR;
using Microsoft.EntityFrameworkCore;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Exceptions;

namespace PCComparator.Application.Features.Equipment.Commands.UpdateEquipment;

public class UpdateEquipmentCommandHandler : IRequestHandler<UpdateEquipmentCommand, EquipmentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IScoringService _scoringService;
    private readonly ICacheService _cacheService;

    public UpdateEquipmentCommandHandler(
        IApplicationDbContext context,
        IScoringService scoringService,
        ICacheService cacheService)
    {
        _context = context;
        _scoringService = scoringService;
        _cacheService = cacheService;
    }

    public async Task<EquipmentResponse> Handle(UpdateEquipmentCommand request, CancellationToken cancellationToken)
    {
        var equipment = await _context.Equipment
            .Where(e => !e.IsDeleted)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (equipment == null)
        {
            throw new NotFoundException($"Equipment with ID {request.Id} not found.");
        }

        equipment.Update(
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

        // Recalculate and update performance score
        var performanceScore = _scoringService.CalculatePerformanceScore(equipment);
        equipment.SetPerformanceScore(performanceScore);

        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate cache after updating equipment
        _cacheService.RemoveByPrefix("equipment:list:");
        _cacheService.Remove($"equipment:{request.Id}");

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
